
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { Product } from '../models/product';

interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface ProductRequest {
  productName: string;
  description?: string;
  price: number;
  categoryId: number;
}

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private apiUrl = 'http://localhost:5099/api/Product';

  constructor(private http: HttpClient) {}

  getAllProducts(): Observable<Product[]> {
    return this.http.get<ApiResponse<Product[]>>(this.apiUrl).pipe(
      map(response => response.data)
    );
  }

  getProductById(id: number): Observable<Product> {
    return this.http.get<ApiResponse<Product>>(
      `${this.apiUrl}/${id}`
    ).pipe(
      map(response => response.data)
    );
  }

  createProduct(product: ProductRequest): Observable<Product> {
    return this.http.post<ApiResponse<Product>>(
      this.apiUrl,
      product
    ).pipe(
      map(response => response.data)
    );
  }

  updateProduct(
    id: number,
    product: ProductRequest
  ): Observable<void> {
    return this.http.put<ApiResponse<null>>(
      `${this.apiUrl}/${id}`,
      product
    ).pipe(
      map(() => undefined)
    );
  }

  deleteProduct(id: number): Observable<void> {
    return this.http.delete<ApiResponse<null>>(
      `${this.apiUrl}/${id}`
    ).pipe(
      map(() => undefined)
    );
  }
}
