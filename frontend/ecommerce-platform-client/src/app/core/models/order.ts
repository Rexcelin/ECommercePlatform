export interface OrderItem {
  productId: number;
  productName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

export interface Order {
  orderId: number;
  userId: number;
  status: string;
  createdAtUtc: string;
  cancelledAtUtc: string | null;
  items: OrderItem[];
  totalAmount: number;
}
