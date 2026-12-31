import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api-url';
import { EventDto, EventSeatDto } from '../models/event';

@Injectable({ providedIn: 'root' })
export class EventService {
  constructor(private http: HttpClient) { }

  getAll(): Observable<EventDto[]> {
    return this.http.get<EventDto[]>(`${API_URL}/Events`);
  }
  getTop10(date: string): Observable<EventDto[]> {
    return this.http.get<EventDto[]>(`${API_URL}/Events/top10`, { params: { date } });
  }
  getSeats(eventId: number): Observable<EventSeatDto[]> {
    return this.http.get<EventSeatDto[]>(`${API_URL}/Events/${eventId}/seats`);
  }
}