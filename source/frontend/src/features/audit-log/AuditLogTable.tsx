import { formatDateTime, humanize } from '../../shared/lib/format';
import type { AuditLogEntry } from './audit-log.types';

const GUID_PATTERN = /^[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12}$/i;

export function AuditLogTable({ entries }: { entries: AuditLogEntry[] }) {
  return (
    <div className="table-wrap">
      <table className="table table-dense audit-table">
        <thead>
          <tr>
            <th scope="col">Time</th>
            <th scope="col">Actor</th>
            <th scope="col">Event</th>
            <th scope="col">Target</th>
            <th scope="col">Result</th>
            <th scope="col">Details</th>
          </tr>
        </thead>
        <tbody>
          {entries.map((entry) => (
            <tr key={entry.id}>
              <td className="nowrap tabular">{formatDateTime(entry.timestamp)}</td>
              <td><Actor entry={entry} /></td>
              <td className="nowrap">{humanize(entry.eventType)}</td>
              <td><Target entry={entry} /></td>
              <td><span className={`result result-${entry.result.toLowerCase()}`}>{entry.result}</span></td>
              <td className="audit-details mono">{entry.details ?? ''}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

function Actor({ entry }: { entry: AuditLogEntry }) {
  if (!entry.actorUsername) {
    return <span className="muted">Anonymous</span>;
  }
  // Failed sign-ins record whatever was typed, which may not be a real account.
  if (!entry.actorUserId) {
    return <span className="truncate muted" title={`Typed at sign-in: ${entry.actorUsername}`}>{entry.actorUsername}</span>;
  }
  return <span className="truncate">{entry.actorUsername}</span>;
}

function Target({ entry }: { entry: AuditLogEntry }) {
  const { targetType, targetId } = entry;
  if (!targetId) {
    return <span>{targetType}</span>;
  }
  // The last GUID group is what tells records apart (seeded ids share a prefix, v7 ids share a time prefix).
  const shortId = GUID_PATTERN.test(targetId) ? `…${targetId.slice(-12)}` : targetId;
  return (
    <span className="target" title={targetId}>
      {targetType} <span className="mono muted truncate">{shortId}</span>
    </span>
  );
}
