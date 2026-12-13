import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './admin-orders.html',
  styleUrl: './admin-orders.css'
})
export class AdminOrders implements OnInit {

  orders: Order[] = [];
  loading = false;
  errorMessage = '';
  successMessage = '';

  constructor(private orderService: OrderService) {}

  ngOnInit(): void {
    this.loadOrders();
  }

  loadOrders(): void {
    this.loading = true;
    this.errorMessage = '';

    this.orderService.getAllOrders().subscribe({
      next: (data) => {
        this.orders = data;
        this.loading = false;
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to load orders.';
        this.loading = false;
      }
    });
  }

  getNextStatus(status: string): string | null {
    switch (status) {
      case 'Pending':
        return 'Confirmed';
      case 'Confirmed':
        return 'Shipped';
      case 'Shipped':
        return 'Delivered';
      default:
        return null;
    }
  }

  updateStatus(order: Order): void {
    const nextStatus = this.getNextStatus(order.orderStatus);

    if (!nextStatus) {
      return;
    }

    this.orderService.updateOrderStatus(
      order.orderId,
      nextStatus
    ).subscribe({
      next: () => {
        this.successMessage =
          `Order #${order.orderId} updated to ${nextStatus}.`;

        this.loadOrders();
      },
      error: (error) => {
        this.errorMessage =
          error.error?.message || 'Unable to update order status.';
      }
    });
  }
}