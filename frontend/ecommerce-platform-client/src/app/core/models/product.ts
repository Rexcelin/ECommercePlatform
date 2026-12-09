export interface Product {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  isActive: boolean;
}

export interface ProductCreateRequest {
  productName: string;
  description: string | null;
  price: number;
  categoryId: number;
  isActive: boolean;
}

export type ProductUpdateRequest = ProductCreateRequest;
