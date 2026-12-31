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
export interface EventSeatDto {
  seatId: number;
  rowNumber: number;
  seatNumber: number;
  isAccessible: boolean;
  zoneName: string;
  zoneColor: string;
  price: number;
  isTaken: boolean;
}