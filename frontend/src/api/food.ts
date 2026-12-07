import { get, listPath, post, put } from '@/api/client';

import type { AddFoodRequest, Food, ListParams, PagedResponse } from '@/types';

export const addFood = (food: AddFoodRequest): Promise<string> => post<string>('/api/foods', food);

export const getFood = (id: string): Promise<Food> => get<Food>(`/api/foods/${id}`);

export const updateFood = (id: string, food: AddFoodRequest): Promise<void> => put<void>(`/api/foods/${id}`, food);

export const listFoods = (params: ListParams): Promise<PagedResponse<Food>> =>
  get<PagedResponse<Food>>(listPath('/api/foods', params));
