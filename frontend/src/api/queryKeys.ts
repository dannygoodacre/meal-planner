import { listFoods } from '@/api/food';
import { listMeals } from '@/api/meal';
import { listMealPlans } from '@/api/mealPlan';

import type { Food, ListParams, Meal, MealPlan, PagedResponse } from '@/types';
import type { QueryKey } from '@tanstack/react-query';

// Every key starts with its entity's `all`, so invalidating `all` covers details and lists.
export const queryKeys = {
  food: {
    all: ['food'] as const,
    detail: (id: string) => ['food', 'detail', id] as const,
    list: (params: ListParams) => ['food', 'list', params] as const
  },
  meal: {
    all: ['meal'] as const,
    detail: (id: string) => ['meal', 'detail', id] as const,
    list: (params: ListParams) => ['meal', 'list', params] as const
  },
  mealPlan: {
    all: ['meal-plan'] as const,
    detail: (id: string) => ['meal-plan', 'detail', id] as const,
    list: (params: ListParams) => ['meal-plan', 'list', params] as const
  }
};

export interface SearchQuery<T> {
  queryKey: QueryKey;
  queryFn: () => Promise<PagedResponse<T>>;
}

// The popovers show the top 10 matches.
const searchParams = (term: string): ListParams => ({ q: term, page: 1, count: 10 });

export const foodSearchQuery = (term: string): SearchQuery<Food> => ({
  queryKey: queryKeys.food.list(searchParams(term)),
  queryFn: () => listFoods(searchParams(term))
});

export const mealSearchQuery = (term: string): SearchQuery<Meal> => ({
  queryKey: queryKeys.meal.list(searchParams(term)),
  queryFn: () => listMeals(searchParams(term))
});

export const mealPlanSearchQuery = (term: string): SearchQuery<MealPlan> => ({
  queryKey: queryKeys.mealPlan.list(searchParams(term)),
  queryFn: () => listMealPlans(searchParams(term))
});
