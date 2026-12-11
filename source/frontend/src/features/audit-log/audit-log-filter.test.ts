import { describe, expect, it } from 'vitest';
import { rangeError, readPage, recentDraft, toApiFilter, toLocalInput } from './audit-log-filter';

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

describe('recentDraft', () => {
  it('starts the given number of hours before now and leaves the end open', () => {
    const now = new Date(2026, 2, 8, 9, 5, 42);

    expect(recentDraft(draft('', '2026-01-01T00:00', 'Logout'), 24, now)).toEqual({
      eventType: 'Logout',
      from: '2026-03-07T09:05',
      to: '',
    });
  });

  it('formats local time the way the date picker expects', () => {
    expect(toLocalInput(new Date(2026, 0, 2, 3, 4))).toBe('2026-01-02T03:04');
  });
});
