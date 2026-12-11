
import { Component, OnInit } from '@angular/core';
import { CommonModule, CurrencyPipe } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { HttpClient } from '@angular/common/http';

import { CartItem } from '../../models/cart-item';
import { CartService } from '../../services/cart.service';

interface CheckoutResponse {
  success: boolean;
  message: string;
  data: {
    orderId: number;
    orderDate: string;
    totalAmount: number;
    orderStatus: string;
    paymentStatus: string;
  };
}

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, CurrencyPipe, FormsModule, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css'
})
export class Checkout implements OnInit {

  cartItems: CartItem[] = [];
  total = 0;

  userId: number | null = null;
  deliveryAddress = '';
  paymentMethod = 'Cash on Delivery';

  loading = false;
  errorMessage = '';
  successMessage = '';
  orderId: number | null = null;

  private apiUrl = 'https://localhost:7087/api/Orders/checkout';

  constructor(
    private http: HttpClient,
    private cartService: CartService
  ) {}

  ngOnInit(): void {
    this.cartItems = this.cartService.getCartItems();
    this.total = this.cartService.getTotal();
  }

  placeOrder(): void {
    this.errorMessage = '';
    this.successMessage = '';

    if (!this.cartItems.length) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    if (!this.userId || this.userId < 1) {
      this.errorMessage = 'Enter a valid User ID.';
      return;
    }

    if (this.deliveryAddress.trim().length < 5 ||
        this.deliveryAddress.trim().length > 300) {
      this.errorMessage = 'Address must contain between 5 and 300 characters.';
      return;
    }

    const request = {
      userId: this.userId,
      deliveryAddress: this.deliveryAddress.trim(),
      paymentMethod: this.paymentMethod,
      items: this.cartItems.map(item => ({
        productId: item.product.productId,
        quantity: item.quantity
      }))
    };

    this.loading = true;

    this.http.post<CheckoutResponse>(this.apiUrl, request).subscribe({
      next: (response) => {
        this.loading = false;

        if (response.success) {
          this.orderId = response.data.orderId;
          this.successMessage = response.message || 'Order placed successfully!';
          this.cartService.clearCart();
          this.cartItems = [];
          this.total = 0;
        } else {
          this.errorMessage = response.message || 'Unable to place order.';
        }
      },
      error: (error) => {
        this.loading = false;
        console.error('Checkout failed:', error);
        this.errorMessage =
          error.error?.message || 'Order placement failed. Please try again.';
      }
    });
  }
}
