export interface OrderDto {
  id: number;
  orderNumber: string;
  eventId: number;
  fullName: string;
  email: string;
  phone: string;
  needsAccessibility: boolean;
  termsAccepted: boolean;
  totalPrice: number;
  createdAt: string;
  seatIds: number[];
}

export interface CreateOrderDto {
  eventId: number;
  fullName: string;
  email: string;
  phone: string;
  needsAccessibility: boolean;
  termsAccepted: boolean;
  seatIds: number[];
}