import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { EventCard } from '../../../shared/event-card/event-card';
import { EventService } from '../../../core/services/event-service';
import { EventDto } from '../../../core/models/event';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-events-list',
  imports: [CommonModule, EventCard, FormsModule],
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
        const now = new Date();
        this.events.set(data.filter(e => e.isActive && new Date(e.startDateTime) > now));
        this.loading.set(false);
      },
      error: () => {
        this.error.set('לא הצלחנו לטעון את ההצגות. נסי שוב מאוחר יותר.');
        this.loading.set(false);
      },
      
      
    });
    
  }
  searchText = '';
  fromDate = '';
  toDate = '';
  onlyAvailable = false;
  minPrice = 0;

  get filteredEvents(): EventDto[] {
    return this.events().filter(e => {
      const date = e.startDateTime.slice(0, 10);

      return e.title.includes(this.searchText.trim())
        && (!this.fromDate || date >= this.fromDate)
        && (!this.toDate || date <= this.toDate)
        && (!this.onlyAvailable || e.availableSeats > 0)
        && e.minPrice >= this.minPrice;
    });
  }

  clearFilters() {
    this.searchText = '';
    this.fromDate = '';
    this.toDate = '';
    this.onlyAvailable = false;
    this.minPrice = 0;
  }
}