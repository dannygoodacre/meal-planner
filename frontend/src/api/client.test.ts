import { describe, expect, it } from 'vitest';

import { listPath } from '@/api/client';

describe('listPath', () => {
  it('includes the term, page and count', () => {
    expect(listPath('/api/foods', { q: 'ban ana', page: 2, count: 20 })).toBe('/api/foods?q=ban+ana&page=2&count=20');
  });

  it('omits an empty term', () => {
    expect(listPath('/api/foods', { q: '', page: 1, count: 20 })).toBe('/api/foods?page=1&count=20');
  });
});
