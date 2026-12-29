import { Component, OnInit } from '@angular/core';
import { EventService } from '../../../core/services/event-service';

@Component({
  selector: 'app-home',
  imports: [],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home implements OnInit {
  constructor(private eventService: EventService) {}

  ngOnInit() {
    this.eventService.getAll().subscribe({
      next: data => console.log('הצגות:', data),
      error: err => console.error('שגיאה:', err),
    });
  }
}