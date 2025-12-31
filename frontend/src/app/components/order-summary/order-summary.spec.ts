import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OrderSummaryComponent } from './order-summary';
import { OrderService } from '../../services/order.service';
import { provideHttpClient } from '@angular/common/http';
import { of, throwError } from 'rxjs';
import { Order } from '../../models/order.models';
import { By } from '@angular/platform-browser';
import { SimpleChange } from '@angular/core';
import { vi } from 'vitest';

describe('OrderSummaryComponent', () => {
  let component: OrderSummaryComponent;
  let fixture: ComponentFixture<OrderSummaryComponent>;
  let getOrderSpy: ReturnType<typeof vi.fn>;

  const mockOrder: Order = {
    orderId: 'ORD-001',
    customerName: 'John Doe',
    totalAmount: 149.99,
    currentStatus: 'Delivered',
    orderDate: '2025-12-28T10:30:00Z',
  };

  beforeEach(async () => {
    getOrderSpy = vi.fn();
    const mockOrderService = {
      getOrder: getOrderSpy,
      getOrderHistory: vi.fn(),
    };

    await TestBed.configureTestingModule({
      imports: [OrderSummaryComponent],
      providers: [provideHttpClient(), { provide: OrderService, useValue: mockOrderService }],
    }).compileComponents();

    fixture = TestBed.createComponent(OrderSummaryComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should call getOrder() when orderId input changes', () => {
    getOrderSpy.mockReturnValue(of(mockOrder));

    component.orderId = 'ORD-001';
    component.ngOnChanges({
      orderId: new SimpleChange(null, 'ORD-001', true),
    });

    expect(getOrderSpy).toHaveBeenCalledWith('ORD-001');
  });

  it('should display order summary when loaded', () => {
    getOrderSpy.mockReturnValue(of(mockOrder));

    component.orderId = 'ORD-001';
    component.ngOnChanges({
      orderId: new SimpleChange(null, 'ORD-001', true),
    });
    fixture.detectChanges();

    const customerName = fixture.debugElement.query(By.css('.customer-name'));
    const totalAmount = fixture.debugElement.query(By.css('.total-amount'));
    const status = fixture.debugElement.query(By.css('.status-badge'));

    expect(customerName).toBeTruthy();
    expect(customerName.nativeElement.textContent).toContain('John Doe');
    expect(totalAmount).toBeTruthy();
    expect(totalAmount.nativeElement.textContent).toContain('149.99');
    expect(status).toBeTruthy();
    expect(status.nativeElement.textContent).toContain('Delivered');
  });

  it('should show loading spinner while fetching', () => {
    getOrderSpy.mockReturnValue(of(mockOrder));

    component.orderId = 'ORD-001';
    component.loading = true;
    fixture.detectChanges();

    const loadingSpinner = fixture.debugElement.query(By.css('.loading'));
    expect(loadingSpinner).toBeTruthy();
  });

  it('should show error message on API failure', () => {
    const errorResponse = { status: 404, statusText: 'Not Found' };
    getOrderSpy.mockReturnValue(throwError(() => errorResponse));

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
