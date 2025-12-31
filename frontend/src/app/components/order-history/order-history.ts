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
import { OrderStatusHistory } from '../../models/order.models';

@Component({
  selector: 'app-order-history',
  imports: [CommonModule],
  templateUrl: './order-history.html',
  styleUrl: './order-history.scss',
})
export class OrderHistoryComponent implements OnChanges {
  @Input() orderId = '';

  private readonly orderService = inject(OrderService);
  private readonly cdr = inject(ChangeDetectorRef);

  history: OrderStatusHistory[] = [];
  loading = false;
  error = '';

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['orderId'] && this.orderId) {
      this.loadHistory();
    }
  }

  private loadHistory(): void {
    this.loading = true;
    this.error = '';
    this.history = [];

    this.orderService.getOrderHistory(this.orderId).subscribe({
      next: (history) => {
        this.history = history;
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: () => {
        this.error = 'Failed to load order history. Please try again.';
        this.loading = false;
        this.cdr.detectChanges();
      },
    });
  }
}
