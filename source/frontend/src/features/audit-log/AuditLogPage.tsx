import { useCallback, useState, type FormEvent } from 'react';
import { useSearchParams } from 'react-router';
import { EmptyState, InlineError, LoadError, Loading } from '../../shared/components/DataStates';
import { PageHeader } from '../../shared/components/PageHeader';
import { humanize } from '../../shared/lib/format';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { listAuditLogs } from './audit-log.api';
import { AUDIT_EVENT_TYPES } from './audit-log.types';
import { rangeError, readDraft, readPage, recentDraft, toApiFilter, writeParams, type FilterDraft } from './audit-log-filter';
import { AuditLogTable } from './AuditLogTable';

const QUICK_RANGES = [
  { label: 'Last hour', hours: 1 },
  { label: 'Last 24 hours', hours: 24 },
  { label: 'Last 7 days', hours: 24 * 7 },
] as const;

export function AuditLogPage() {
  const [searchParams, setSearchParams] = useSearchParams();
  const queryKey = searchParams.toString();
  const applied = readDraft(searchParams);

  const [draft, setDraft] = useState<FilterDraft>(applied);
  const [syncedKey, setSyncedKey] = useState(queryKey);
  const [formError, setFormError] = useState<string | null>(null);

  // Back/forward changes the URL; keep the form showing what is applied.
  if (queryKey !== syncedKey) {
    setSyncedKey(queryKey);
    setDraft(applied);
  }

  const logs = useAsyncData(
    useCallback(() => {
      const params = new URLSearchParams(queryKey);
      return listAuditLogs(toApiFilter(readDraft(params), readPage(params)));
    }, [queryKey]),
  );

  const handleApply = (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    const error = rangeError(draft);
    setFormError(error);
    if (!error) {
      setSearchParams(writeParams(draft));
    }
  };

  const handleReset = () => {
    setFormError(null);
    setSearchParams({});
  };

  const applyRecent = (hours: number) => {
    setFormError(null);
    setSearchParams(writeParams(recentDraft(draft, hours)));
  };

  const goToPage = (next: number) => setSearchParams(writeParams(applied, next));
  const hasFilter = Boolean(applied.eventType || applied.from || applied.to);

  return (
    <>
      <PageHeader title="Audit log" subtitle="Security events recorded by the system. Entries cannot be changed or deleted." />

      <form className="filter-bar" onSubmit={handleApply} noValidate>
        <div className="field">
          <label className="field-label" htmlFor="filter-event">Event</label>
          <select id="filter-event" value={draft.eventType} onChange={(event) => setDraft({ ...draft, eventType: event.target.value })}>
            <option value="">All events</option>
            {AUDIT_EVENT_TYPES.map((type) => (
              <option key={type} value={type}>{humanize(type)}</option>
            ))}
          </select>
        </div>
        <div className="field">
          <label className="field-label" htmlFor="filter-from">From</label>
          <input id="filter-from" type="datetime-local" value={draft.from} onChange={(event) => setDraft({ ...draft, from: event.target.value })} />
        </div>
        <div className="field">
          <label className="field-label" htmlFor="filter-to">To</label>
          <input id="filter-to" type="datetime-local" value={draft.to} onChange={(event) => setDraft({ ...draft, to: event.target.value })} />
        </div>
        <div className="filter-actions">
          <button type="submit" className="button button-primary">Apply</button>
          {hasFilter && <button type="button" className="button button-secondary" onClick={handleReset}>Clear</button>}
        </div>
        <div className="quick-ranges" role="group" aria-label="Quick time ranges">
          <span className="quick-ranges-label">Quick range</span>
          {QUICK_RANGES.map((range) => (
            <button key={range.hours} type="button" className="chip" onClick={() => applyRecent(range.hours)}>
              {range.label}
            </button>
          ))}
        </div>
        <InlineError message={formError} />
      </form>

      <section className="card card-flush">
        {logs.error ? (
          <LoadError error={logs.error} onRetry={logs.reload} />
        ) : !logs.data ? (
          <Loading />
        ) : logs.data.items.length === 0 ? (
          <EmptyState>{hasFilter ? 'No events match these filters.' : 'No events have been recorded yet.'}</EmptyState>
        ) : (
          <>
            <AuditLogTable entries={logs.data.items} />
            <Pagination
              page={logs.data.page}
              pageSize={logs.data.pageSize}
              totalCount={logs.data.totalCount}
              loading={logs.loading}
              onPageChange={goToPage}
            />
          </>
        )}
      </section>
    </>
  );
}

interface PaginationProps {
  page: number;
  pageSize: number;
  totalCount: number;
  loading: boolean;
  onPageChange: (page: number) => void;
}

function Pagination({ page, pageSize, totalCount, loading, onPageChange }: PaginationProps) {
  const first = (page - 1) * pageSize + 1;
  const last = Math.min(page * pageSize, totalCount);
  const lastPage = Math.max(1, Math.ceil(totalCount / pageSize));

  return (
    <div className="pagination">
      <span className="muted tabular">
        {totalCount === 0 ? 'No entries' : `${first}–${last} of ${totalCount.toLocaleString('en-US')}`}
      </span>
      <div className="pagination-buttons">
        <button type="button" className="button button-secondary button-small" onClick={() => onPageChange(page - 1)} disabled={page <= 1 || loading}>
          Newer
        </button>
        <button type="button" className="button button-secondary button-small" onClick={() => onPageChange(page + 1)} disabled={page >= lastPage || loading}>
          Older
        </button>
      </div>
    </div>
  );
}
