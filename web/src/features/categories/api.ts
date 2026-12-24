"use client";

import { api } from "@/lib/axios";
import type { Category, CreateCategoryRequest } from "./types";

export async function getCategories(): Promise<Category[]> {
  const response = await api.get<Category[]>("/categories");
  return response.data;
}

export async function createCategory(
  payload: CreateCategoryRequest
): Promise<Category> {
  const response = await api.post<Category>("/categories", payload);
  return response.data;
}
