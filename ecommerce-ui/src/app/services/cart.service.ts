
import { Injectable } from '@angular/core';
import { BehaviorSubject } from 'rxjs';

import { Product } from '../models/product';
import { CartItem } from '../models/cart-item';

@Injectable({
  providedIn: 'root'
})
export class CartService {

  private readonly storageKey = 'ecommerce-cart';

  private cartItemsSubject = new BehaviorSubject<CartItem[]>(
    this.loadCart()
  );

  cartItems$ = this.cartItemsSubject.asObservable();

  private loadCart(): CartItem[] {
    try {
      const savedCart = localStorage.getItem(this.storageKey);
      return savedCart ? JSON.parse(savedCart) : [];
    } catch {
      return [];
    }
  }

  private saveCart(items: CartItem[]): void {
    localStorage.setItem(this.storageKey, JSON.stringify(items));
    this.cartItemsSubject.next(items);
  }

  getCartItems(): CartItem[] {
    return this.cartItemsSubject.value;
  }

  addToCart(product: Product): void {
    const items = [...this.getCartItems()];
    const existingItem = items.find(
      item => item.product.productId === product.productId
    );

    if (existingItem) {
      existingItem.quantity++;
    } else {
      items.push({
        product,
        quantity: 1
      });
    }

    this.saveCart(items);
  }

  updateQuantity(productId: number, quantity: number): void {
    if (quantity < 1) {
      this.removeFromCart(productId);
      return;
    }

    const items = this.getCartItems().map(item =>
      item.product.productId === productId
        ? { ...item, quantity }
        : item
    );

    this.saveCart(items);
  }

  removeFromCart(productId: number): void {
    const items = this.getCartItems().filter(
      item => item.product.productId !== productId
    );

    this.saveCart(items);
  }

  clearCart(): void {
    this.saveCart([]);
  }

  getTotal(): number {
    return this.getCartItems().reduce(
      (total, item) => total + item.product.price * item.quantity,
      0
    );
  }

  getItemCount(): number {
    return this.getCartItems().reduce(
      (count, item) => count + item.quantity,
      0
    );
  }
}
