export interface Order {
  orderId: string;
  customerName: string;
  totalAmount: number;
  currentStatus: string;
  orderDate: string;
}

export interface OrderStatusHistory {
  status: string;
  statusDate: string;
  notes: string;
}
