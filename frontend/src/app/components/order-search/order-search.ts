import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { OrderSummaryComponent } from '../order-summary/order-summary';
import { OrderHistoryComponent } from '../order-history/order-history';

@Component({
  selector: 'app-order-search',
  imports: [CommonModule, FormsModule, OrderSummaryComponent, OrderHistoryComponent],
  templateUrl: './order-search.html',
  styleUrl: './order-search.scss',
})
export class OrderSearchComponent {
  orderNumber = '';
  searchedOrderId = '';
  errorMessage = '';

  searchOrder(): void {
    // Clear previous state
    this.errorMessage = '';
    this.searchedOrderId = '';

    // Validate empty input
    if (!this.orderNumber.trim()) {
      this.errorMessage = 'Order number is required';
      return;
    }

    // Validate format (must be ORD-XXX where XXX is one or more digits)
    const orderPattern = /^ORD-\d+$/;
    if (!orderPattern.test(this.orderNumber.trim())) {
      this.errorMessage = 'Order number must be in the format ORD-XXX (e.g., ORD-001)';
      return;
    }

    // Valid order - set the searchedOrderId to trigger child components
    this.searchedOrderId = this.orderNumber.trim();
  }
}
