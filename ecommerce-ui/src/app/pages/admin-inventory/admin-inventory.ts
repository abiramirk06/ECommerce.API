import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Inventory } from '../../models/inventory';
import { InventoryService } from '../../services/inventory.service';

@Component({
  selector: 'app-admin-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-inventory.html',
  styleUrl: './admin-inventory.css'
})
export class AdminInventory implements OnInit {
  inventory: Inventory[] = [];
  filteredInventory: Inventory[] = [];

  filter: 'all' | 'low' | 'out' = 'all';
  loading = false;
  errorMessage = '';
  successMessage = '';

  constructor(private inventoryService: InventoryService) {}

  ngOnInit(): void {
    this.loadInventory();
  }

  loadInventory(): void {
    this.loading = true;
    this.errorMessage = '';

    this.inventoryService.getAllInventory().subscribe({
      next: (data) => {
        this.inventory = data;
        this.applyFilter();
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Unable to load inventory.';
        this.loading = false;
      }
    });
  }

  applyFilter(): void {
    if (this.filter === 'low') {
      this.filteredInventory = this.inventory.filter(item => item.isLowStock);
    } else if (this.filter === 'out') {
      this.filteredInventory = this.inventory.filter(item => item.isOutOfStock);
    } else {
      this.filteredInventory = [...this.inventory];
    }
  }

  setFilter(filter: 'all' | 'low' | 'out'): void {
    this.filter = filter;
    this.applyFilter();
  }

  updateStock(item: Inventory): void {
    this.successMessage = '';
    this.errorMessage = '';

    if (item.availableStock < 0 || item.reorderLevel < 0) {
      this.errorMessage = 'Stock and reorder level cannot be negative.';
      return;
    }

    this.inventoryService.updateInventory(item.productId, {
      availableStock: item.availableStock,
      reorderLevel: item.reorderLevel
    }).subscribe({
      next: (updatedItem) => {
        Object.assign(item, updatedItem);
        this.successMessage = `${item.productName} inventory updated successfully.`;
        this.applyFilter();
      },
      error: () => {
        this.errorMessage = 'Failed to update inventory. Please try again.';
      }
    });
  }
}