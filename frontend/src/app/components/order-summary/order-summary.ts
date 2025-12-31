import {
  Component,
  Input,
  OnChanges,
  SimpleChanges,
  inject,
  ChangeDetectorRef,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../services/order.service';
import { Order } from '../../models/order.models';

@Component({
  selector: 'app-order-summary',
  imports: [CommonModule],
  templateUrl: './order-summary.html',
  styleUrl: './order-summary.scss',
})
export class OrderSummaryComponent implements OnChanges {
  @Input() orderId = '';

  private readonly orderService = inject(OrderService);
  private readonly cdr = inject(ChangeDetectorRef);

  order: Order | null = null;
  loading = false;
  error = '';

  getStatusClass(status: string): string {
    const statusMap: Record<string, string> = {
      'Order Placed': 'order-placed',
      Processing: 'processing',
      Shipped: 'shipped',
      'Out for Delivery': 'out-for-delivery',
      Delivered: 'delivered',
      Cancelled: 'cancelled',
    };
    return statusMap[status] || '';
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['orderId'] && this.orderId) {
      this.loadOrder();
    }
  }

  private loadOrder(): void {
    this.loading = true;
    this.error = '';
    this.order = null;

    this.orderService.getOrder(this.orderId).subscribe({
      next: (order) => {
        this.order = order;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.error = 'Failed to load order. Please try again.';
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }
}
