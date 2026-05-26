export type GiftDirection = 'TheyGaveMe' | 'IGaveThem';

export interface GiftItem {
  id: number;
  name: string;
  estimatedValue: number;
  direction: GiftDirection;
}

export interface UpsertGiftItemRequest {
  name: string;
  estimatedValue: number;
  direction: GiftDirection;
}

export interface PriceEstimateSuggestion {
  title: string;
  price: string;
  source: string;
  link?: string;
}
