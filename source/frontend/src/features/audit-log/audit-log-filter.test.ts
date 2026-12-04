import { describe, expect, it } from 'vitest';
import { rangeError, readPage, toApiFilter } from './audit-log-filter';

const draft = (from = '', to = '', eventType = '') => ({ eventType, from, to });

describe('toApiFilter', () => {
  it('includes the whole minute picked as "To"', () => {
    const filter = toApiFilter(draft('2026-03-01T10:00', '2026-03-01T11:00'), 1);

    expect(filter.from).toBe(new Date('2026-03-01T10:00').toISOString());
    expect(filter.to).toBe(new Date(new Date('2026-03-01T11:00').getTime() + 59_999).toISOString());
  });

  it('ignores an event type that is not in the list', () => {
    expect(toApiFilter(draft('', '', "LoginFailed' OR 1=1"), 1).eventType).toBeUndefined();
    expect(toApiFilter(draft('', '', 'LoginFailed'), 1).eventType).toBe('LoginFailed');
  });
});

describe('rangeError', () => {
  it('rejects a range that ends before it starts', () => {
    expect(rangeError(draft('2026-03-02T00:00', '2026-03-01T00:00'))).not.toBeNull();
  });

  it('accepts a single minute and open ranges', () => {
    expect(rangeError(draft('2026-03-01T11:00', '2026-03-01T11:00'))).toBeNull();
    expect(rangeError(draft('2026-03-01T11:00', ''))).toBeNull();
  });
});

describe('readPage', () => {
  it.each([[null, 1], ['3', 3], ['0', 1], ['-2', 1], ['1.5', 1], ['abc', 1]])('reads %j as page %i', (value, page) => {
    const params = new URLSearchParams(value === null ? '' : `page=${value}`);
    expect(readPage(params)).toBe(page);
  });
});
