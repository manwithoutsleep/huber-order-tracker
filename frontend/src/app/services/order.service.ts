import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order, OrderStatusHistory } from '../models/order.models';
import { environment } from '../../environments/environment';

export interface OrderValidationResult {
  isValid: boolean;
  errorMessage?: string;
}

@Injectable({
  providedIn: 'root',
})
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly apiBaseUrl = environment.apiBaseUrl;

  getOrder(orderId: string): Observable<Order> {
    return this.http.get<Order>(`${this.apiBaseUrl}/orders/${orderId}`);
  }

  getOrderHistory(orderId: string): Observable<OrderStatusHistory[]> {
    return this.http.get<OrderStatusHistory[]>(`${this.apiBaseUrl}/orders/${orderId}/history`);
  }

  validateOrder(orderId: string): Observable<OrderValidationResult> {
    return this.http.get<OrderValidationResult>(`${this.apiBaseUrl}/orders/${orderId}/validate`);
  }
}
