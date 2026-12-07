import { get, listPath, post, put } from '@/api/client';

import type { AddMealRequest, ListParams, Meal, PagedResponse } from '@/types';

export const addMeal = (meal: AddMealRequest): Promise<string> => post<string>('/api/meals', meal);

export const getMeal = (id: string): Promise<Meal> => get<Meal>(`/api/meals/${id}`);

export const updateMeal = (id: string, meal: AddMealRequest): Promise<void> => put<void>(`/api/meals/${id}`, meal);

export const listMeals = (params: ListParams): Promise<PagedResponse<Meal>> =>
  get<PagedResponse<Meal>>(listPath('/api/meals', params));
