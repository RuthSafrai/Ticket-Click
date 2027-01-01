import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_URL } from '../api-url';
import { CreateOrderDto, OrderDto } from '../models/order';

@Injectable({ providedIn: 'root' })
export class OrderService {
  constructor(private http: HttpClient) {}

  create(order: CreateOrderDto): Observable<OrderDto> {
    return this.http.post<OrderDto>(`${API_URL}/Order`, order);
  }
}