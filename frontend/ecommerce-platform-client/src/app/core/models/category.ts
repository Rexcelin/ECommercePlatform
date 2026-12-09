export interface Category {
  categoryId: number;
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export interface CategoryCreateRequest {
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export type CategoryUpdateRequest = CategoryCreateRequest;
