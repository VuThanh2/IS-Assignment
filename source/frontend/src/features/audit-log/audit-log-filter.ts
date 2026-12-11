import { AUDIT_EVENT_TYPES, type AuditEventType, type AuditLogFilter } from './audit-log.types';

const MINUTE_MS = 60_000;

/** What the filter form edits; times are `datetime-local` values in the browser's time zone. */
export interface FilterDraft {
  eventType: string;
  from: string;
  to: string;
}

export function readDraft(params: URLSearchParams): FilterDraft {
  return {
    eventType: params.get('event') ?? '',
    from: params.get('from') ?? '',
    to: params.get('to') ?? '',
  };
}

export function writeParams(draft: FilterDraft, page = 1): Record<string, string> {
  const params: Record<string, string> = {};
  if (draft.eventType) params.event = draft.eventType;
  if (draft.from) params.from = draft.from;
  if (draft.to) params.to = draft.to;
  if (page > 1) params.page = String(page);
  return params;
}

export function readPage(params: URLSearchParams): number {
  const page = Number(params.get('page'));
  return Number.isInteger(page) && page > 0 ? page : 1;
}

export function toApiFilter(draft: FilterDraft, page: number): AuditLogFilter {
  return {
    eventType: isEventType(draft.eventType) ? draft.eventType : undefined,
    from: toInstant(draft.from),
    to: toInstant(draft.to, MINUTE_MS - 1),
    page,
  };
}

/** A draft covering the last `hours` up to now, keeping the chosen event type. */
export function recentDraft(draft: FilterDraft, hours: number, now = new Date()): FilterDraft {
  return { ...draft, from: toLocalInput(new Date(now.getTime() - hours * 60 * MINUTE_MS)), to: '' };
}

/** `datetime-local` value (local time, whole minutes) for a date. */
export function toLocalInput(date: Date): string {
  const pad = (value: number) => String(value).padStart(2, '0');
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}T${pad(date.getHours())}:${pad(date.getMinutes())}`;
}

export function rangeError(draft: FilterDraft): string | null {
  const from = toInstant(draft.from);
  const to = toInstant(draft.to);
  return from && to && from > to ? '“To” must be later than “From”.' : null;
}

/** The picker works in whole minutes, so "To 11:00" must still include 11:00:30. */
function toInstant(local: string, offsetMs = 0): string | undefined {
  if (!local) {
    return undefined;
  }
  const time = new Date(local).getTime();
  return Number.isNaN(time) ? undefined : new Date(time + offsetMs).toISOString();
}

function isEventType(value: string): value is AuditEventType {
  return (AUDIT_EVENT_TYPES as readonly string[]).includes(value);
}

