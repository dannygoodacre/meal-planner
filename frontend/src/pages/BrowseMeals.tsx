import { Hamburger, Plus } from 'lucide-react';
import { useNavigate } from 'react-router-dom';

import { listMeals } from '@/api/meal';
import { queryKeys } from '@/api/queryKeys';
import BrowseTable, { EditCell, NameCell } from '@/components/BrowseTable';
import FormCard from '@/components/FormCard';
import { MacroCells, MacroHeaderCells } from '@/components/MacroColumns';
import { Button } from '@/components/ui/button';
import { TableCell, TableHead } from '@/components/ui/table';
import { useBrowse } from '@/hooks/useBrowse';
import { calculateMealMacros } from '@/macros';

export default function BrowseMealsPage() {
  const browse = useBrowse({ queryKey: queryKeys.meal.list, queryFn: listMeals });

  const navigate = useNavigate();

  return (
    <FormCard
      icon={Hamburger}
      title='Meals'
      description='Browse all meals'
      wide
      actions={
        <Button type='button' className='cursor-pointer' onClick={() => navigate('/meal/new')}>
          <Plus className='mr-2 h-4 w-4' /> New meal
        </Button>
      }
    >
      <BrowseTable
        browse={browse}
        emptyText='No meals yet.'
        noMatchText={q => `No meals match '${q}'.`}
        onAdd={() => navigate('/meal/new')}
        header={
          <>
            <TableHead className='text-xs w-[26%]'>Name</TableHead>
            <TableHead className='text-xs w-[10%]'>Ingredients</TableHead>
            <MacroHeaderCells />
            <TableHead className='w-[6%]' />
          </>
        }
        renderRow={item => (
          <>
            <NameCell name={item.name} to={`/meal/${item.id}`} />
            <TableCell>{item.ingredients.length}</TableCell>
            <MacroCells macros={calculateMealMacros(item.ingredients)} />
            <EditCell name={item.name} to={`/meal/${item.id}?edit=true`} />
          </>
        )}
      />
    </FormCard>
  );
}
