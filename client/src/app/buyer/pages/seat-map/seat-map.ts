import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { EventService } from '../../../core/services/event-service';
import { EventDto, EventSeatDto } from '../../../core/models/event';
import { FormsModule } from '@angular/forms';
import { OrderDraftService } from '../../../core/services/order-draft-service';

@Component({
  selector: 'app-seat-map',
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './seat-map.html',
  styleUrl: './seat-map.css',
})
export class SeatMap implements OnInit {
  event = signal<EventDto | undefined>(undefined);
  rows = signal<EventSeatDto[][]>([]);
  zones = signal<EventSeatDto[]>([]);
  loading = signal(true);
  error = signal('');
  message = '';
  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private eventService: EventService,
    public draft: OrderDraftService,
  ) { }

  ngOnInit() {
    this.message = this.draft.message;
    this.draft.message = '';
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (this.draft.eventId !== id) {
      this.draft.start(id);
    }
    forkJoin({
      events: this.eventService.getAll(),
      seats: this.eventService.getSeats(id),
    }).subscribe({
      next: data => {
        this.event.set(data.events.find(e => e.id === id));
        this.rows.set(this.buildRows(data.seats));
        this.zones.set(this.buildZones(data.seats));
        // משאירים מהבחירה הקודמת רק מושבים שעדיין פנויים
        this.draft.seats = data.seats.filter(s => this.isSelected(s) && !s.isTaken);
        this.loading.set(false);
      },
      error: err => {
        this.error.set(err.status === 404 ? 'ההצגה לא נמצאה.' : 'לא הצלחנו לטעון את המפה.');
        this.loading.set(false);
      },
    });
  }

  // הופך רשימה אחת של 140 מושבים ל-10 שורות
  buildRows(seats: EventSeatDto[]): EventSeatDto[][] {
    const rowNumbers = [...new Set(seats.map(s => s.rowNumber))].sort((a, b) => a - b);

    return rowNumbers.map(row =>
      seats.filter(s => s.rowNumber === row).sort((a, b) => a.seatNumber - b.seatNumber));
  }

  // לוקח מושב אחד מכל אזור, בשביל מקרא המחירים
  buildZones(seats: EventSeatDto[]): EventSeatDto[] {
    return seats.filter((s, i) => seats.findIndex(x => x.zoneName === s.zoneName) === i);
  }
  // הסבר למה אי אפשר להזמין. טקסט ריק = אפשר
  get closedMessage(): string {
    const e = this.event();
    if (!e) return '';
    if (!e.isActive) return 'ההצגה אינה פתוחה להזמנות.';
    if (new Date(e.startDateTime) <= new Date()) return 'ההצגה כבר התחילה, אי אפשר להזמין.';
    return '';
  }

  isSelected(seat: EventSeatDto): boolean {
    return this.draft.seats.some(s => s.seatId === seat.seatId);
  }

  canSelect(seat: EventSeatDto): boolean {
    return !this.closedMessage && !seat.isTaken
      && (!seat.isAccessible || this.draft.needsAccessibility);
  }

  toggleSeat(seat: EventSeatDto) {
    this.draft.seats = this.isSelected(seat)
      ? this.draft.seats.filter(s => s.seatId !== seat.seatId)
      : [...this.draft.seats, seat];
  }

  setAccessibility(value: boolean) {
    this.draft.needsAccessibility = value;
    if (!value) {
      this.draft.seats = this.draft.seats.filter(s => !s.isAccessible);
    }
  }

  goToOrder() {
    this.router.navigate(['/events', this.draft.eventId, 'order']);
  }
  clearSeats() {
    this.draft.seats = [];
  }
}