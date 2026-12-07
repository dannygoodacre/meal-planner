import { getMeal } from '@/api/meal';
import { queryKeys } from '@/api/queryKeys';
import DetailLoader from '@/components/DetailLoader';
import MealForm from '@/features/meals/MealForm';
import { useEditParam } from '@/hooks/useEditParam';

export default function ViewMealPage() {
  const [startEditable, clearEdit] = useEditParam();

  return (
    <DetailLoader queryKey={queryKeys.meal.detail} queryFn={getMeal}>
      {meal => <MealForm initialState={meal} startEditable={startEditable} onEditEnd={clearEdit} />}
    </DetailLoader>
  );
}
