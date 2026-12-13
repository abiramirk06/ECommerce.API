import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Order } from '../models/order';

interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class OrderService {

  private apiUrl = 'http://localhost:5099/api/Orders';

  constructor(private http: HttpClient) {}

  // Get all orders (Admin)
  getAllOrders(): Observable<Order[]> {
    return this.http.get<ApiResponse<Order[]>>(
      `${this.apiUrl}/all`
    ).pipe(
      map(response => response.data)
    );
  }

  // Update order status (Admin)
  updateOrderStatus(orderId: number, orderStatus: string): Observable<void> {
    return this.http.put<ApiResponse<null>>(
      `${this.apiUrl}/${orderId}/status`,
      { orderStatus }
    ).pipe(
      map(() => undefined)
    );
  }
}