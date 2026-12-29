export interface EventDto {
  id: number;
  title: string;
  description: string | null;
  startDateTime: string;
  basePrice: number;
  imageUrl: string | null;
  isActive: boolean;
  availableSeats: number;
  availableAccessibleSeats: number;
  minPrice: number;
}