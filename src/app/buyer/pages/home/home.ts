import { Component, OnInit, signal } from '@angular/core';
import { CommonModule, formatDate } from '@angular/common';
import { RouterLink } from '@angular/router';
import { EventService } from '../../../core/services/event-service';
import { EventDto } from '../../../core/models/event';
import { EventCard } from '../../../shared/event-card/event-card';

@Component({
  selector: 'app-home',
  imports: [CommonModule, RouterLink, EventCard],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  events = signal<EventDto[]>([]);
  loading = signal(true);
  error = signal('');

  constructor(private eventService: EventService) {}

  ngOnInit() {
    const now = formatDate(new Date(), "yyyy-MM-dd'T'HH:mm:ss", 'en-US');

    this.eventService.getTop10(now).subscribe({
      next: data => {
        this.events.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('לא הצלחנו לטעון את ההצגות. נסי שוב מאוחר יותר.');
        this.loading.set(false);
      },
    });
  }
}