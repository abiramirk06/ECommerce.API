import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { Inventory, UpdateInventoryRequest } from '../models/inventory';

interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

@Injectable({
  providedIn: 'root'
})
export class InventoryService {
  private apiUrl = 'http://localhost:5099/api/Inventory';

  constructor(private http: HttpClient) {}

  getAllInventory(): Observable<Inventory[]> {
    return this.http.get<ApiResponse<Inventory[]>>(this.apiUrl)
      .pipe(map(response => response.data));
  }

  getLowStock(): Observable<Inventory[]> {
    return this.http.get<ApiResponse<Inventory[]>>(`${this.apiUrl}/low-stock`)
      .pipe(map(response => response.data));
  }

  getOutOfStock(): Observable<Inventory[]> {
    return this.http.get<ApiResponse<Inventory[]>>(`${this.apiUrl}/out-of-stock`)
      .pipe(map(response => response.data));
  }

  updateInventory(
    productId: number,
    request: UpdateInventoryRequest
  ): Observable<Inventory> {
    return this.http.put<ApiResponse<Inventory>>(
      `${this.apiUrl}/product/${productId}`,
      request
    ).pipe(map(response => response.data));
  }
}