import { Component, inject, ChangeDetectorRef } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { OrderSummaryComponent } from '../order-summary/order-summary';
import { OrderHistoryComponent } from '../order-history/order-history';
import { OrderService } from '../../services/order.service';

@Component({
  selector: 'app-order-search',
  imports: [CommonModule, FormsModule, OrderSummaryComponent, OrderHistoryComponent],
  templateUrl: './order-search.html',
  styleUrl: './order-search.scss',
})
export class OrderSearchComponent {
  private readonly orderService = inject(OrderService);
  private readonly cdr = inject(ChangeDetectorRef);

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
      this.errorMessage =
        'The input is not a valid order number. Please enter an order number in the format "ORD-000".';
      return;
    }

    // Validate order exists by calling the API
    const orderId = this.orderNumber.trim();
    this.orderService.validateOrder(orderId).subscribe({
      next: (result) => {
        if (result.isValid) {
          // Order exists - set searchedOrderId to trigger child components
          this.searchedOrderId = orderId;
        } else {
          // Order doesn't exist - show error message
          this.errorMessage = result.errorMessage || 'An unexpected error occurred.';
        }
        this.cdr.detectChanges();
      },
    });
  }
}
