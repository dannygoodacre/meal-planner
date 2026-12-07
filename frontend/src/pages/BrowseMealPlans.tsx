import { List, Plus } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

import { listMealPlans } from '@/api/mealPlan';
import { queryKeys } from '@/api/queryKeys';
import BrowseTable, { EditCell, NameCell } from '@/components/BrowseTable';
import FormCard from '@/components/FormCard';
import { MacroCells, MacroHeaderCells } from '@/components/MacroColumns';
import { Button } from '@/components/ui/button';
import { TableCell, TableHead } from '@/components/ui/table';
import { useBrowse } from '@/hooks/useBrowse';
import { calculatePlanMacros } from '@/macros';

export default function BrowseMealPlansPage() {
  const browse = useBrowse({ queryKey: queryKeys.mealPlan.list, queryFn: listMealPlans });

  const navigate = useNavigate();

  return (
    <FormCard
      icon={List}
      title='Meal plans'
      description='Browse all meal plans'
      wide
      actions={
        <Button type='button' className='cursor-pointer' onClick={() => navigate('/mealplan/new')}>
          <Plus className='mr-2 h-4 w-4' /> New meal plan
        </Button>
      }
    >
      <BrowseTable
        browse={browse}
        emptyText='No meal plans yet.'
        noMatchText={q => `No meal plans match '${q}'.`}
        onAdd={() => navigate('/mealplan/new')}
        header={
          <>
            <TableHead className='text-xs w-[28%]'>Name</TableHead>
            <TableHead className='text-xs w-[8%]'>Meals</TableHead>
            <MacroHeaderCells />
            <TableHead className='w-[6%]' />
          </>
        }
        renderRow={item => (
          <>
            <NameCell name={item.name} to={`/mealplan/${item.id}`} />
            <TableCell>{item.meals.length}</TableCell>
            <MacroCells macros={calculatePlanMacros(item.meals)} />
            <EditCell name={item.name} to={`/mealplan/${item.id}?edit=true`} />
          </>
        )}
      />
    </FormCard>
  );
}
