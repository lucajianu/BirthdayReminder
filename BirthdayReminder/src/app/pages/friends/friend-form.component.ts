import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { MatSelectModule } from '@angular/material/select';
import { MatDividerModule } from '@angular/material/divider';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatChipsModule } from '@angular/material/chips';
import { FriendsService } from '../../services/friends.service';
import { GiftsService } from '../../services/gifts.service';
import { GiftItem, PriceEstimateSuggestion } from '../../models/gift.model';

@Component({
  selector: 'app-friend-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatCardModule, MatFormFieldModule, MatInputModule,
    MatButtonModule, MatIconModule, MatDatepickerModule,
    MatNativeDateModule, MatSnackBarModule, MatSelectModule,
    MatDividerModule, MatProgressSpinnerModule, MatChipsModule
  ],
  templateUrl: './friend-form.component.html',
  styleUrls: ['./friend-form.component.css']
})
export class FriendFormComponent implements OnInit {
  form: FormGroup;
  giftForm: FormGroup;

  isEdit = false;
  friendId?: number;
  loading = false;
  errorMessage = '';

  gifts: GiftItem[] = [];
  addingGift = false;
  estimating = false;
  priceSuggestions: PriceEstimateSuggestion[] = [];
  estimateError = '';

  get totalTheyGaveMe(): number {
    return this.gifts
      .filter(g => g.direction === 'TheyGaveMe')
      .reduce((s, g) => s + g.estimatedValue, 0);
  }

  get totalIGaveThem(): number {
    return this.gifts
      .filter(g => g.direction === 'IGaveThem')
      .reduce((s, g) => s + g.estimatedValue, 0);
  }

  constructor(
    private fb: FormBuilder,
    private friendsService: FriendsService,
    private giftsService: GiftsService,
    private route: ActivatedRoute,
    private router: Router,
    private snackBar: MatSnackBar
  ) {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(200)]],
      birthDate: [null, Validators.required]
    });

    this.giftForm = this.fb.group({
      name: ['', [Validators.required, Validators.maxLength(300)]],
      direction: ['IGaveThem', Validators.required],
      estimatedValue: [0, [Validators.required, Validators.min(0)]]
    });
  }

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEdit = true;
      this.friendId = +id;
      this.friendsService.getById(this.friendId).subscribe(friend => {
        this.form.patchValue({
          name: friend.name,
          birthDate: new Date(friend.birthDate)
        });
        this.gifts = friend.gifts;
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) return;
    this.loading = true;
    this.errorMessage = '';

    const value = this.form.value;
    const d = value.birthDate as Date;
    const localDate = d.getFullYear() + '-'
      + String(d.getMonth() + 1).padStart(2, '0') + '-'
      + String(d.getDate()).padStart(2, '0');

    const request = { name: value.name, birthDate: localDate };

    const operation = this.isEdit
      ? this.friendsService.update(this.friendId!, request)
      : this.friendsService.create(request);

    operation.subscribe({
      next: (saved) => {
        if (!this.isEdit) {
          this.snackBar.open('Friend added!', 'OK', { duration: 3000 });
          this.router.navigate(['/friends', saved.id, 'edit']);
        } else {
          this.snackBar.open('Friend updated!', 'OK', { duration: 3000 });
          this.loading = false;
        }
      },
      error: () => {
        this.errorMessage = 'Something went wrong. Please try again.';
        this.loading = false;
      }
    });
  }

  estimatePrice(): void {
    const name = this.giftForm.get('name')?.value;
    if (!name) return;
    this.estimating = true;
    this.priceSuggestions = [];
    this.estimateError = '';

    this.giftsService.estimatePrice(name).subscribe({
      next: (results) => {
        this.priceSuggestions = results;
        if (results.length === 0) {
          this.estimateError = 'No prices found. Try a more specific name.';
        }
        this.estimating = false;
      },
      error: () => {
        this.estimateError = 'Price lookup failed. Make sure your SerpAPI key is configured.';
        this.estimating = false;
      }
    });
  }

  applySuggestion(s: PriceEstimateSuggestion): void {
    const numericPrice = parseFloat(s.price.replace(/[^0-9.]/g, ''));
    if (!isNaN(numericPrice)) {
      this.giftForm.patchValue({ estimatedValue: numericPrice });
    }
    this.priceSuggestions = [];
  }

  addGift(): void {
    if (this.giftForm.invalid || !this.friendId) return;
    this.addingGift = true;

    const value = this.giftForm.value;
    this.giftsService.addGift(this.friendId, {
      name: value.name,
      estimatedValue: +value.estimatedValue,
      direction: value.direction
    }).subscribe({
      next: (gift) => {
        this.gifts = [...this.gifts, gift];
        this.giftForm.reset({ direction: 'IGaveThem', estimatedValue: 0, name: '' });
        this.priceSuggestions = [];
        this.snackBar.open('Gift added!', 'OK', { duration: 2000 });
        this.addingGift = false;
      },
      error: () => {
        this.snackBar.open('Failed to add gift.', 'OK', { duration: 3000 });
        this.addingGift = false;
      }
    });
  }

  deleteGift(gift: GiftItem): void {
    if (!this.friendId) return;
    this.giftsService.deleteGift(this.friendId, gift.id).subscribe({
      next: () => {
        this.gifts = this.gifts.filter(g => g.id !== gift.id);
        this.snackBar.open('Gift removed.', 'OK', { duration: 2000 });
      }
    });
  }
}
