import { Pencil, Search } from 'lucide-react';
import { Link } from 'react-router-dom';

import Loading from '@/components/Loading';
import Pagination from '@/components/Pagination';
import { Button } from '@/components/ui/button';
import { Input } from '@/components/ui/input';
import { Table, TableBody, TableCell, TableHeader, TableRow } from '@/components/ui/table';

import type { Browse } from '@/hooks/useBrowse';
import type { SearchableItem } from '@/types';
import type { ReactNode } from 'react';

interface BrowseTableProps<T extends SearchableItem> {
  browse: Browse<T>;
  emptyText: string;
  noMatchText: (q: string) => string;
  onAdd: () => void;
  // The header row's cells.
  header: ReactNode;
  // One row's cells.
  renderRow: (item: T) => ReactNode;
}

export default function BrowseTable<T extends SearchableItem>({
  browse: { filter, setFilter, q, page, pageCount, setPage, query },
  emptyText,
  noMatchText,
  onAdd,
  header,
  renderRow
}: BrowseTableProps<T>) {
  const { data, isLoading, isError, error } = query;

  return (
    <>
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
            {noMatchText(q)}{' '}
            <Button type='button' variant='link' className='cursor-pointer p-0' onClick={() => setFilter('')}>
              Clear the filter
            </Button>
          </Message>
        ) : (
          <Message>
            {emptyText}{' '}
            <Button type='button' variant='link' className='cursor-pointer p-0' onClick={onAdd}>
              Add some
            </Button>
          </Message>
        )
      ) : (
        <>
          <div className='rounded-md border'>
            <Table className='table-fixed w-full'>
              <TableHeader className='bg-muted/50'>
                <TableRow>{header}</TableRow>
              </TableHeader>

              <TableBody>
                {data.items.map(item => (
                  <TableRow key={item.id}>{renderRow(item)}</TableRow>
                ))}
              </TableBody>
            </Table>
          </div>

          <Pagination page={page} pageCount={pageCount} onPageChange={setPage} />
        </>
      )}
    </>
  );
}

export function NameCell({ name, to }: { name: string; to: string }) {
  return (
    <TableCell className='truncate'>
      <Link to={to} className='hover:underline' title={name}>
        {name}
      </Link>
    </TableCell>
  );
}

// Links when given `to`, otherwise calls `onClick`.
export function EditCell({ name, to, onClick }: { name: string; to?: string; onClick?: () => void }) {
  const label = `Edit ${name}`;

  const icon = <Pencil className='h-4 w-4' />;

  return (
    <TableCell>
      <Button
        variant='ghost'
        size='icon'
        className='h-7 w-7 text-muted-foreground cursor-pointer'
        title={label}
        aria-label={label}
        asChild={!!to}
        onClick={onClick}
      >
        {to ? <Link to={to}>{icon}</Link> : icon}
      </Button>
    </TableCell>
  );
}

function Message({ children }: { children: ReactNode }) {
  return <div className='p-6 text-center text-sm text-muted-foreground'>{children}</div>;
}
