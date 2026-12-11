import { useState } from 'react';
import { Carrot, Plus } from 'lucide-react';

import { listFoods } from '@/api/food';
import { queryKeys } from '@/api/queryKeys';
import BrowseTable, { EditCell, NameCell } from '@/components/BrowseTable';
import FormCard from '@/components/FormCard';
import { MacroCells, MacroHeaderCells } from '@/components/MacroColumns';
import { Button } from '@/components/ui/button';
import { Dialog, DialogContent } from '@/components/ui/dialog';
import { TableCell, TableHead } from '@/components/ui/table';
import AddNewFood from '@/features/food/AddNewFood';
import UpdateFood from '@/features/food/UpdateFood';
import { useBrowse } from '@/hooks/useBrowse';
import { unitLabel } from '@/macros';

import type { Food } from '@/types';

export default function BrowseFoodPage() {
  const browse = useBrowse({ queryKey: queryKeys.food.list, queryFn: listFoods });

  const [isAdding, setIsAdding] = useState(false);

  const [editing, setEditing] = useState<Food | null>(null);

  return (
    <FormCard
      icon={Carrot}
      title='Food'
      description='Browse all food'
      wide
      actions={
        <Button type='button' className='cursor-pointer' onClick={() => setIsAdding(true)}>
          <Plus className='mr-2 h-4 w-4' /> New food
        </Button>
      }
    >
      <BrowseTable
        browse={browse}
        emptyText='No food yet.'
        noMatchText={q => `No food matches '${q}'.`}
        onAdd={() => setIsAdding(true)}
        header={
          <>
            <TableHead className='text-xs w-[28%]'>Name</TableHead>
            <TableHead className='text-xs w-[8%]'>Per</TableHead>
            <MacroHeaderCells />
            <TableHead className='w-[6%]' />
          </>
        }
        renderRow={food => (
          <>
            <NameCell name={food.name} to={`/food/${food.id}`} />
            <TableCell>
              {food.referenceQuantity}
              {food.unit === 'Count' ? ' ' : ''}
              {unitLabel(food.unit)}
            </TableCell>
            <MacroCells macros={food} />
            <EditCell name={food.name} onClick={() => setEditing(food)} />
          </>
        )}
      />

      <Dialog open={isAdding} onOpenChange={setIsAdding}>
        <DialogContent className='sm:max-w-120' showCloseButton={false}>
          <AddNewFood embedded onCreated={() => setIsAdding(false)} onCancel={() => setIsAdding(false)} />
        </DialogContent>
      </Dialog>

      <Dialog open={!!editing} onOpenChange={open => !open && setEditing(null)}>
        <DialogContent className='sm:max-w-120' showCloseButton={false}>
          {editing && (
            <UpdateFood
              key={editing.id}
              initialState={editing}
              startEditable
              embedded
              onSaved={() => setEditing(null)}
              onCancel={() => setEditing(null)}
            />
          )}
        </DialogContent>
      </Dialog>
    </FormCard>
  );
}
