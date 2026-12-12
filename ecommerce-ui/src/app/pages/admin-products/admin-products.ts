
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import {
  ProductService,
  ProductRequest
} from '../../services/product.service';

import { CategoryService } from '../../services/category.service';

import { Product } from '../../models/product';
import { Category } from '../../models/category';

@Component({
  selector: 'app-admin-products',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-products.html',
  styleUrl: './admin-products.css'
})
export class AdminProducts implements OnInit {

  products: Product[] = [];
  categories: Category[] = [];

  product: ProductRequest = {
    productName: '',
    description: '',
    price: 0,
    categoryId: 0
  };

  editingId: number | null = null;
  message = '';
  errorMessage = '';

  constructor(
    private productService: ProductService,
    private categoryService: CategoryService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
  }

  loadProducts(): void {
    this.productService.getAllProducts().subscribe({
      next: data => this.products = data,
      error: () => this.errorMessage = 'Unable to load products.'
    });
  }

  loadCategories(): void {
    this.categoryService.getAllCategories().subscribe({
      next: data => this.categories = data,
      error: () => this.errorMessage = 'Unable to load categories.'
    });
  }

  saveProduct(): void {

    this.message = '';
    this.errorMessage = '';

    if (
      !this.product.productName.trim() ||
      this.product.productName.trim().length < 3 ||
      this.product.productName.length > 100 ||
      this.product.price < 0.01 ||
      this.product.price > 99999999.99 ||
      !Number.isFinite(this.product.price) ||
      !Number.isInteger(this.product.categoryId) ||
      this.product.categoryId < 1 ||
      (this.product.description?.length ?? 0) > 500
    ) {
      this.errorMessage = 'Please enter valid product details.';
      return;
    }

    const request: ProductRequest = {
      ...this.product,
      productName: this.product.productName.trim()
    };

    if (this.editingId === null) {
      this.productService.createProduct(request).subscribe({
        next: () => {
          this.message = 'Product added successfully.';
          this.resetForm();
          this.loadProducts();
        },
        error: error => {
          this.errorMessage =
            error.error?.message || 'Unable to add product.';
        }
      });
    } else {
      this.productService.updateProduct(
        this.editingId,
        request
      ).subscribe({
        next: () => {
          this.message = 'Product updated successfully.';
          this.resetForm();
          this.loadProducts();
        },
        error: error => {
          this.errorMessage =
            error.error?.message || 'Unable to update product.';
        }
      });
    }
  }

  editProduct(item: Product): void {
    this.editingId = item.productId;

    this.product = {
      productName: item.productName,
      description: item.description ?? '',
      price: item.price,
      categoryId: item.categoryId
    };

    this.message = '';
    this.errorMessage = '';
  }

  deleteProduct(id: number): void {

    if (!confirm('Are you sure you want to delete this product?')) {
      return;
    }

    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.message = 'Product deleted successfully.';
        this.loadProducts();
      },
      error: error => {
        this.errorMessage =
          error.error?.message || 'Unable to delete product.';
      }
    });
  }

  resetForm(): void {
    this.editingId = null;

    this.product = {
      productName: '',
      description: '',
      price: 0,
      categoryId: 0
    };
  }
}
