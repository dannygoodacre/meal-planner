import { useState } from 'react';
import { Carrot, Pencil, Plus, Search } from 'lucide-react';
import { Link } from 'react-router-dom';

import { listFoods } from '@/api/food';
import { queryKeys } from '@/api/queryKeys';
import FormCard from '@/components/FormCard';
import Loading from '@/components/Loading';
import { MacroCells, MacroHeaderCells } from '@/components/MacroColumns';
import Pagination from '@/components/Pagination';
import { Button } from '@/components/ui/button';
import { Dialog, DialogContent, DialogHeader } from '@/components/ui/dialog';
import { Input } from '@/components/ui/input';
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from '@/components/ui/table';
import AddNewFood from '@/features/food/AddNewFood';
import UpdateFood from '@/features/food/UpdateFood';
import { useBrowse } from '@/hooks/useBrowse';
import { unitLabel } from '@/macros';

import type { Food } from '@/types';
import type { ReactNode } from 'react';

export default function BrowseFoodPage() {
  const { filter, setFilter, q, page, pageCount, setPage, query } = useBrowse({
    queryKey: queryKeys.food.list,
    queryFn: listFoods
  });

  const [isAdding, setIsAdding] = useState(false);

  const [editing, setEditing] = useState<Food | null>(null);

  const { data, isLoading, isError, error } = query;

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
      <div className='relative'>
        <Search className='absolute left-2.5 top-2.5 h-4 w-4 text-muted-foreground' />
        <Input
          value={filter}
          onChange={e => setFilter(e.target.value)}
          className='pl-9'
          placeholder='Filter by name...'
          aria-label='Filter by name'
        />
      </div>

      {isLoading ? (
        <Loading />
      ) : isError ? (
        <Message>{error.message}</Message>
      ) : !data?.totalCount ? (
        q ? (
          <Message>
            No food matches '{q}'.{' '}
            <Button type='button' variant='link' className='cursor-pointer p-0' onClick={() => setFilter('')}>
              Clear the filter
            </Button>
          </Message>
        ) : (
          <Message>
            No food yet.{' '}
            <Button type='button' variant='link' className='cursor-pointer p-0' onClick={() => setIsAdding(true)}>
              Add some
            </Button>
          </Message>
        )
      ) : (
        <>
          <div className='rounded-md border'>
            <Table className='table-fixed w-full'>
              <TableHeader className='bg-muted/50'>
                <TableRow>
                  <TableHead className='text-xs w-[28%]'>Name</TableHead>
                  <TableHead className='text-xs w-[8%]'>Per</TableHead>
                  <MacroHeaderCells />
                  <TableHead className='w-[6%]' />
                </TableRow>
              </TableHeader>

              <TableBody>
                {data.items.map(food => (
                  <TableRow key={food.id}>
                    <TableCell className='truncate'>
                      <Link to={`/food/${food.id}`} className='hover:underline' title={food.name}>
                        {food.name}
                      </Link>
                    </TableCell>
                    <TableCell>
                      {food.referenceQuantity}
                      {food.unit === 'Count' ? ' ' : ''}
                      {unitLabel(food.unit)}
                    </TableCell>
                    <MacroCells macros={food} />
                    <TableCell>
                      <Button
                        type='button'
                        variant='ghost'
                        size='icon'
                        className='h-7 w-7 text-muted-foreground cursor-pointer'
                        onClick={() => setEditing(food)}
                        title={`Edit ${food.name}`}
                        aria-label={`Edit ${food.name}`}
                      >
                        <Pencil className='h-4 w-4' />
                      </Button>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </div>

          <Pagination page={page} pageCount={pageCount} onPageChange={setPage} />
        </>
      )}

      <Dialog open={isAdding} onOpenChange={setIsAdding}>
        <DialogContent className='sm:max-w-120'>
          <DialogHeader />
          <AddNewFood onCreated={() => setIsAdding(false)} />
        </DialogContent>
      </Dialog>

      <Dialog open={!!editing} onOpenChange={open => !open && setEditing(null)}>
        <DialogContent className='sm:max-w-120'>
          <DialogHeader />
          {editing && (
            <UpdateFood
              key={editing.id}
              initialState={editing}
              startEditable
              onSaved={() => setEditing(null)}
              onCancel={() => setEditing(null)}
            />
          )}
        </DialogContent>
      </Dialog>
    </FormCard>
  );
}

function Message({ children }: { children: ReactNode }) {
  return <div className='p-6 text-center text-sm text-muted-foreground'>{children}</div>;
}
