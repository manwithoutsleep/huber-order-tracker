import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OrderSearchComponent } from './order-search';
import { provideHttpClient } from '@angular/common/http';
import { By } from '@angular/platform-browser';

describe('OrderSearchComponent', () => {
  let component: OrderSearchComponent;
  let fixture: ComponentFixture<OrderSearchComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderSearchComponent],
      providers: [provideHttpClient()],
    }).compileComponents();

    fixture = TestBed.createComponent(OrderSearchComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('should have order number input field', () => {
    const input = fixture.debugElement.query(By.css('input[type="text"]'));
    expect(input).toBeTruthy();
    expect(input.nativeElement.placeholder).toContain('ORD-');
  });

  it('should have View Order button', () => {
    const button = fixture.debugElement.query(By.css('button[type="submit"]'));
    expect(button).toBeTruthy();
    expect(button.nativeElement.textContent).toContain('View Order');
  });

  it('should show error for empty input', () => {
    component.orderNumber = '';
    component.searchOrder();
    fixture.detectChanges();

    expect(component.errorMessage).toBeTruthy();
    expect(component.errorMessage).toContain('required');

    const errorElement = fixture.debugElement.query(By.css('.error-message'));
    expect(errorElement).toBeTruthy();
  });

  it('should show error for invalid format (not ORD-XXX)', () => {
    component.orderNumber = 'INVALID';
    component.searchOrder();
    fixture.detectChanges();

    expect(component.errorMessage).toBeTruthy();
    expect(component.errorMessage).toContain('ORD-');

    const errorElement = fixture.debugElement.query(By.css('.error-message'));
    expect(errorElement).toBeTruthy();
  });

  it('should pass orderId to child components on valid submit', () => {
    component.orderNumber = 'ORD-001';
    component.searchOrder();
    fixture.detectChanges();

    expect(component.searchedOrderId).toBe('ORD-001');
    expect(component.errorMessage).toBe('');

    const summaryComponent = fixture.debugElement.query(By.css('app-order-summary'));
    const historyComponent = fixture.debugElement.query(By.css('app-order-history'));

    expect(summaryComponent).toBeTruthy();
    expect(historyComponent).toBeTruthy();
  });

  it('should clear previous results on new search', () => {
    // First search - verify it sets the searchedOrderId
    component.searchedOrderId = 'ORD-001';
    component.errorMessage = '';

    // Now search with a different order
    component.orderNumber = 'ORD-002';
    component.searchOrder();

    // Should have cleared old value and set new value
    expect(component.searchedOrderId).toBe('ORD-002');
    expect(component.errorMessage).toBe('');
  });

  it('should hide child components on validation error', () => {
    // Simulate having a previous valid search
    component.searchedOrderId = 'ORD-001';

    // Now search with invalid format
    component.orderNumber = 'INVALID';
    component.searchOrder();

    // Should have cleared searchedOrderId and set error
    expect(component.searchedOrderId).toBe('');
    expect(component.errorMessage).toBeTruthy();
    expect(component.errorMessage).toContain('ORD-');
  });
});
