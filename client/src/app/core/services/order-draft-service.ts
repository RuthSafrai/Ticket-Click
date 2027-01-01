import { Injectable } from '@angular/core';
import { EventSeatDto } from '../models/event';

@Injectable({ providedIn: 'root' })
export class OrderDraftService {
  eventId = 0;
  seats: EventSeatDto[] = [];
  needsAccessibility = false;
    message = '';   // הודעה שעוברת מהטופס למפה

  get total(): number {
    return this.seats.reduce((sum, s) => sum + s.price, 0);
  }

  start(eventId: number) {
    this.eventId = eventId;
    this.seats = [];
    this.needsAccessibility = false;
  }
}