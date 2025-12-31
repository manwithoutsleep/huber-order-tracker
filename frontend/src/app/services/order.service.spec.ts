import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { OrderService } from './order.service';
import { Order, OrderStatusHistory } from '../models/order.models';
import { environment } from '../../environments/environment';

describe('OrderService', () => {
  let service: OrderService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [OrderService, provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(OrderService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  describe('getOrder', () => {
    it('should call GET /api/orders/{orderId}', () => {
      const orderId = 'ORD-001';
      const mockOrder: Order = {
        orderId: 'ORD-001',
        customerName: 'John Doe',
        totalAmount: 149.99,
        currentStatus: 'Delivered',
        orderDate: '2025-12-28T10:30:00Z',
      };

      service.getOrder(orderId).subscribe();

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/orders/${orderId}`);
      expect(req.request.method).toBe('GET');
      req.flush(mockOrder);
    });

    it('should return Order object', () => {
      const orderId = 'ORD-001';
      const mockOrder: Order = {
        orderId: 'ORD-001',
        customerName: 'John Doe',
        totalAmount: 149.99,
        currentStatus: 'Delivered',
        orderDate: '2025-12-28T10:30:00Z',
      };

      service.getOrder(orderId).subscribe((order) => {
        expect(order).toEqual(mockOrder);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/orders/${orderId}`);
      req.flush(mockOrder);
    });

    it('should propagate HTTP errors', () => {
      const orderId = 'ORD-999';
      const errorMessage = 'Order not found';

      service.getOrder(orderId).subscribe({
        next: () => {
          throw new Error('should have failed with 404 error');
        },
        error: (error) => {
          expect(error.status).toBe(404);
        },
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/orders/${orderId}`);
      req.flush(errorMessage, { status: 404, statusText: 'Not Found' });
    });
  });

  describe('getOrderHistory', () => {
    it('should call GET /api/orders/{orderId}/history', () => {
      const orderId = 'ORD-001';
      const mockHistory: OrderStatusHistory[] = [
        {
          status: 'Order Placed',
          statusDate: '2025-12-28T10:30:00Z',
          notes: 'Order received and confirmed',
        },
      ];

      service.getOrderHistory(orderId).subscribe();

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/orders/${orderId}/history`);
      expect(req.request.method).toBe('GET');
      req.flush(mockHistory);
    });

    it('should return OrderStatusHistory array', () => {
      const orderId = 'ORD-001';
      const mockHistory: OrderStatusHistory[] = [
        {
          status: 'Order Placed',
          statusDate: '2025-12-28T10:30:00Z',
          notes: 'Order received and confirmed',
        },
        {
          status: 'Shipped',
          statusDate: '2025-12-29T09:15:00Z',
          notes: 'Package handed to carrier',
        },
      ];

      service.getOrderHistory(orderId).subscribe((history) => {
        expect(history).toEqual(mockHistory);
        expect(history.length).toBe(2);
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/orders/${orderId}/history`);
      req.flush(mockHistory);
    });

    it('should propagate HTTP errors', () => {
      const orderId = 'ORD-999';
      const errorMessage = 'Order not found';

      service.getOrderHistory(orderId).subscribe({
        next: () => {
          throw new Error('should have failed with 404 error');
        },
        error: (error) => {
          expect(error.status).toBe(404);
        },
      });

      const req = httpMock.expectOne(`${environment.apiBaseUrl}/orders/${orderId}/history`);
      req.flush(errorMessage, { status: 404, statusText: 'Not Found' });
    });
  });
});
