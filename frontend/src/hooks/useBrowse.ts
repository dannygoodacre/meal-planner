import { useEffect } from 'react';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { useSearchParams } from 'react-router-dom';

import { useDebounce } from '@/hooks/useDebounce';
import { MIN_SEARCH_LENGTH } from '@/schema';

import type { ListParams, PagedResponse } from '@/types';
import type { QueryKey, UseQueryResult } from '@tanstack/react-query';

const PAGE_SIZE = 20;

interface ListQuery<T> {
  queryKey: (params: ListParams) => QueryKey;
  queryFn: (params: ListParams) => Promise<PagedResponse<T>>;
}

/**
 * Pages through a list, keeping the name filter and page in the URL (`?q=ban&page=2`) so reloads and Back keep the user's place.
 */
export interface Browse<T> {
  filter: string;
  setFilter: (value: string) => void;
  // The filter actually sent: empty below the minimum length.
  q: string;
  page: number;
  pageCount: number;
  setPage: (value: number) => void;
  query: UseQueryResult<PagedResponse<T>>;
}

export function useBrowse<T>({ queryKey, queryFn }: ListQuery<T>): Browse<T> {
  const [searchParams, setSearchParams] = useSearchParams();

  const filter = searchParams.get('q') ?? '';

  const page = Math.max(1, Math.floor(Number(searchParams.get('page'))) || 1);

  const navigate = (nextFilter: string, nextPage: number, replace: boolean) =>
    setSearchParams(
      { ...(nextFilter ? { q: nextFilter } : {}), ...(nextPage > 1 ? { page: String(nextPage) } : {}) },
      { replace }
    );

  const debouncedFilter = useDebounce(filter).trim();

  // Below the minimum length, list everything, as the search popovers do.
  const q = debouncedFilter.length >= MIN_SEARCH_LENGTH ? debouncedFilter : '';

  const params: ListParams = { q, page, count: PAGE_SIZE };

  const query = useQuery({
    queryKey: queryKey(params),
    queryFn: () => queryFn(params),
    placeholderData: keepPreviousData
  });

  const pageCount = Math.ceil((query.data?.totalCount ?? 0) / PAGE_SIZE);

  const isPastTheEnd = !query.isPlaceholderData && pageCount > 0 && page > pageCount;

  useEffect(() => {
    if (isPastTheEnd) {
      setSearchParams(
        current => {
          current.set('page', String(pageCount));

          return current;
        },
        { replace: true }
      );
    }
  }, [isPastTheEnd, pageCount, setSearchParams]);

  return {
    filter,
    // Typing replaces the history entry, so Back doesn't step through keystrokes.
    setFilter: (value: string) => navigate(value, 1, true),
    q,
    page,
    pageCount,
    setPage: (value: number) => navigate(filter, value, false),
    query
  };
}
