import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { EventService } from '../../../core/services/event-service';
import { EventDto } from '../../../core/models/event';

@Component({
  selector: 'app-events-list',
  imports: [CommonModule, RouterLink],
  templateUrl: './events-list.html',
  styleUrl: './events-list.css',
})
export class EventsList implements OnInit {
  events = signal<EventDto[]>([]);
  loading = signal(true);
  error = signal('');

  constructor(private eventService: EventService) {}

  ngOnInit() {
    this.eventService.getAll().subscribe({
      next: data => {
        this.events.set(data.filter(e => e.isActive));
        this.loading.set(false);
      },
      error: () => {
        this.error.set('לא הצלחנו לטעון את ההצגות. נסי שוב מאוחר יותר.');
        this.loading.set(false);
      },
    });
  }
}