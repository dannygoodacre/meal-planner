import { ChevronLeft, ChevronRight } from 'lucide-react';

import { Button } from '@/components/ui/button';

interface PaginationProps {
  page: number;
  pageCount: number;
  onPageChange: (page: number) => void;
}

export default function Pagination({ page, pageCount, onPageChange }: PaginationProps) {
  if (pageCount <= 1) {
    return null;
  }

  return (
    <nav className='flex items-center justify-end gap-2' aria-label='Pagination'>
      <Button
        type='button'
        variant='outline'
        size='icon-sm'
        className='cursor-pointer'
        disabled={page <= 1}
        onClick={() => onPageChange(page - 1)}
        aria-label='Previous page'
      >
        <ChevronLeft />
      </Button>

      <span className='text-xs text-muted-foreground'>
        Page {page} of {pageCount}
      </span>

      <Button
        type='button'
        variant='outline'
        size='icon-sm'
        className='cursor-pointer'
        disabled={page >= pageCount}
        onClick={() => onPageChange(page + 1)}
        aria-label='Next page'
      >
        <ChevronRight />
      </Button>
    </nav>
  );
}
