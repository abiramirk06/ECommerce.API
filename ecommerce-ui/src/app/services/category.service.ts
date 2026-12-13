
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { Category } from '../models/category';

interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
}

export interface CategoryRequest {
  categoryName: string;
  description?: string;
}

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  private apiUrl = 'http://localhost:5099/api/Category';

  constructor(private http: HttpClient) {}

  getAllCategories(): Observable<Category[]> {
    return this.http.get<ApiResponse<Category[]>>(
      this.apiUrl
    ).pipe(
      map(response => response.data)
    );
  }

  createCategory(category: CategoryRequest): Observable<Category> {
    return this.http.post<ApiResponse<Category>>(
      this.apiUrl,
      category
    ).pipe(
      map(response => response.data)
    );
  }

  updateCategory(
    id: number,
    category: CategoryRequest
  ): Observable<void> {
    return this.http.put<ApiResponse<null>>(
      `${this.apiUrl}/${id}`,
      category
    ).pipe(
      map(() => undefined)
    );
  }

  deleteCategory(id: number): Observable<void> {
    return this.http.delete<ApiResponse<null>>(
      `${this.apiUrl}/${id}`
    ).pipe(
      map(() => undefined)
    );
  }
}
