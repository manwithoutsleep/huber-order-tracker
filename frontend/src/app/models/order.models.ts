export interface Order {
  orderId: string;
  customerName: string;
  totalAmount: number;
  currentStatus: string;
  orderDate: string;
}

export interface OrderStatusHistory {
  status: string;
  timestamp: string;
  notes: string;
}
