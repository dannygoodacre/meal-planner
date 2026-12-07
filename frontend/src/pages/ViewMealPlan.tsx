import { getMealPlan } from '@/api/mealPlan';
import { queryKeys } from '@/api/queryKeys';
import DetailLoader from '@/components/DetailLoader';
import MealPlanForm from '@/features/mealplan/MealPlanForm';
import { useEditParam } from '@/hooks/useEditParam';

export default function ViewMealPlanPage() {
  const [startEditable, clearEdit] = useEditParam();

  return (
    <DetailLoader queryKey={queryKeys.mealPlan.detail} queryFn={getMealPlan}>
      {plan => <MealPlanForm initialState={plan} startEditable={startEditable} onEditEnd={clearEdit} />}
    </DetailLoader>
  );
}
