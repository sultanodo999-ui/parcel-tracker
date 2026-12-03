export type ParcelStatus = 'Accepted' | 'InTransit' | 'ArrivedAtBranch' | 'Delivered' | 'Returned';

export const PARCEL_STATUSES: readonly ParcelStatus[] = [
  'Accepted',
  'InTransit',
  'ArrivedAtBranch',
  'Delivered',
  'Returned',
];

export const STATUS_LABELS: Record<ParcelStatus, string> = {
  Accepted: 'Принята',
  InTransit: 'В пути',
  ArrivedAtBranch: 'В отделении',
  Delivered: 'Вручена',
  Returned: 'Возвращена',
};

export const TRACKING_NUMBER_PATTERN = /^[A-Z]{2}\d{9}[A-Z]{2}$/;

export interface Parcel {
  id: number;
  trackingNumber: string;
  senderName: string;
  recipientName: string;
  recipientAddress: string;
  weightKg: number;
  status: ParcelStatus;
  createdAt: string;
  updatedAt: string;
}

export type ParcelRequest = Omit<Parcel, 'id' | 'createdAt' | 'updatedAt'>;

export interface ParcelQuery {
  search: string;
  status: ParcelStatus | '';
  page: number;
  pageSize: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
}
