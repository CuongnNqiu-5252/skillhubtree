export interface Category {
  id: string;
  name: string;
  slug: string;
  description: string | null;
  treeCount: number;
}

export interface CreateCategoryRequest {
  name: string;
  slug?: string;
  description?: string;
}
