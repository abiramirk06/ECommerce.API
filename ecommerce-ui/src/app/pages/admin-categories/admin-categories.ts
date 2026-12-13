
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  CategoryService,
  CategoryRequest
} from '../../services/category.service';

import { Category } from '../../models/category';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-categories.html',
  styleUrl: './admin-categories.css'
})
export class AdminCategories implements OnInit {

  categories: Category[] = [];

  category: CategoryRequest = {
    categoryName: '',
    description: ''
  };

  editingId: number | null = null;

  message = '';
  errorMessage = '';

  constructor(private categoryService: CategoryService) {}

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: data => this.categories = data,
      error: () => {
        this.errorMessage = 'Unable to load categories.';
      }
    });
  }

  saveCategory(): void {

    this.message = '';
    this.errorMessage = '';

    if (
      this.category.categoryName.trim().length < 3 ||
      this.category.categoryName.trim().length > 50 ||
      (this.category.description?.length ?? 0) > 250
    ) {
      this.errorMessage = 'Please enter valid category details.';
      return;
    }

    const request: CategoryRequest = {
      ...this.category,
      categoryName: this.category.categoryName.trim()
    };

    if (this.editingId === null) {

      this.categoryService.createCategory(request).subscribe({
        next: () => {
          this.message = 'Category added successfully.';
          this.resetForm();
          this.loadCategories();
        },
        error: error => {
          this.errorMessage =
            error.error?.message || 'Unable to add category.';
        }
      });

    } else {

      this.categoryService.updateCategory(
        this.editingId,
        request
      ).subscribe({
        next: () => {
          this.message = 'Category updated successfully.';
          this.resetForm();
          this.loadCategories();
        },
        error: error => {
          this.errorMessage =
            error.error?.message || 'Unable to update category.';
        }
      });

    }
  }

  editCategory(item: Category): void {

    this.editingId = item.categoryId;

    this.category = {
      categoryName: item.categoryName,
      description: item.description ?? ''
    };

    this.message = '';
    this.errorMessage = '';
  }

  deleteCategory(id: number): void {

    if (!confirm('Are you sure you want to delete this category?')) {
      return;
    }

    this.categoryService.deleteCategory(id).subscribe({
      next: () => {
        this.message = 'Category deleted successfully.';
        this.loadCategories();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to delete category.';
      }
    });
  }

  resetForm(): void {

    this.editingId = null;

    this.category = {
      categoryName: '',
      description: ''
    };
  }
}
