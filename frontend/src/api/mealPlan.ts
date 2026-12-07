import { get, listPath, post, put } from '@/api/client';

import type { AddMealPlanRequest, ListParams, MealPlan, PagedResponse, UpdateMealPlanRequest } from '@/types';

export const addMealPlan = (mealPlan: AddMealPlanRequest): Promise<string> => post<string>('/api/meal-plans', mealPlan);

export const getMealPlan = (id: string): Promise<MealPlan> => get<MealPlan>(`/api/meal-plans/${id}`);

export const updateMealPlan = (id: string, mealPlan: UpdateMealPlanRequest): Promise<void> =>
  put<void>(`/api/meal-plans/${id}`, mealPlan);

export const listMealPlans = (params: ListParams): Promise<PagedResponse<MealPlan>> =>
  get<PagedResponse<MealPlan>>(listPath('/api/meal-plans', params));
