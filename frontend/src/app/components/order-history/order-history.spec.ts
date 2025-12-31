import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OrderHistoryComponent } from './order-history';
import { OrderService } from '../../services/order.service';
import { provideHttpClient } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { OrderStatusHistory } from '../../models/order.models';
import { By } from '@angular/platform-browser';
import { SimpleChange } from '@angular/core';
import { vi } from 'vitest';

describe('OrderHistoryComponent', () => {
  let component: OrderHistoryComponent;
  let fixture: ComponentFixture<OrderHistoryComponent>;
  let getOrderHistorySpy: ReturnType<typeof vi.fn>;

  const mockHistory: OrderStatusHistory[] = [
    {
      status: 'Order Placed',
      statusDate: '2025-12-28T10:30:00Z',
      notes: 'Order received and confirmed',
    },
    {
      status: 'Processing',
      statusDate: '2025-12-28T14:00:00Z',
      notes: 'Order is being prepared',
    },
    {
      status: 'Shipped',
      statusDate: '2025-12-29T09:15:00Z',
      notes: 'Package handed to carrier',
    },
  ];

  beforeEach(async () => {
    getOrderHistorySpy = vi.fn();
    const mockOrderService = {
      getOrder: vi.fn(),
      getOrderHistory: getOrderHistorySpy,
    };

    await TestBed.configureTestingModule({
      imports: [OrderHistoryComponent],
      providers: [provideHttpClient(), { provide: OrderService, useValue: mockOrderService }],
    }).compileComponents();

    fixture = TestBed.createComponent(OrderHistoryComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should call getOrderHistory() when orderId input changes', () => {
    getOrderHistorySpy.mockReturnValue(of(mockHistory));

    component.orderId = 'ORD-001';
    component.ngOnChanges({
      orderId: new SimpleChange(null, 'ORD-001', true),
    });

    expect(getOrderHistorySpy).toHaveBeenCalledWith('ORD-001');
  });

  it('should display status history timeline', () => {
    getOrderHistorySpy.mockReturnValue(of(mockHistory));

    component.orderId = 'ORD-001';
    component.ngOnChanges({
      orderId: new SimpleChange(null, 'ORD-001', true),
    });
    fixture.detectChanges();

    const historyItems = fixture.debugElement.queryAll(By.css('.history-item'));
    expect(historyItems.length).toBe(3);

    const firstItem = historyItems[0];
    expect(firstItem.nativeElement.textContent).toContain('Order Placed');
    expect(firstItem.nativeElement.textContent).toContain('Order received and confirmed');
  });

  it('should show loading spinner while fetching', () => {
    getOrderHistorySpy.mockReturnValue(of(mockHistory));

    component.orderId = 'ORD-001';
    component.loading = true;
    fixture.detectChanges();

    const loadingSpinner = fixture.debugElement.query(By.css('.loading'));
    expect(loadingSpinner).toBeTruthy();
  });

  it('should show error message on API failure', () => {
    const errorResponse = { status: 404, statusText: 'Not Found' };
    getOrderHistorySpy.mockReturnValue(throwError(() => errorResponse));

    component.orderId = 'ORD-999';
    component.ngOnChanges({
      orderId: new SimpleChange(null, 'ORD-999', true),
    });
    fixture.detectChanges();

    expect(component.error).toBeTruthy();

    const errorElement = fixture.debugElement.query(By.css('.error'));
    expect(errorElement).toBeTruthy();
  });
});
