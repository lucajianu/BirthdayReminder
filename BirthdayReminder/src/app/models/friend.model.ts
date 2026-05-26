import { GiftItem } from './gift.model';

export interface Friend {
  id: number;
  name: string;
  birthDate: string;
  daysUntilBirthday: number;
  gifts: GiftItem[];
  totalTheyGaveMe: number;
  totalIGaveThem: number;
}

export interface UpsertFriendRequest {
  name: string;
  birthDate: string;
}
