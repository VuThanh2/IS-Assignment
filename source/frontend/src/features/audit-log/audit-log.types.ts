export const AUDIT_EVENT_TYPES = [
  'LoginSucceeded',
  'LoginFailed',
  'Logout',
  'UserCreated',
  'UserDisabled',
  'UserEnabled',
  'RoleAssigned',
  'RoleRemoved',
  'GradeCreated',
  'GradeUpdated',
  'GradeModificationRejected',
  'RecordAccessDenied',
  'AccessDenied',
  'EnrollmentCreated',
  'EnrollmentRemoved',
] as const;

export type AuditEventType = (typeof AUDIT_EVENT_TYPES)[number];

type AuditResult = 'Success' | 'Failure' | 'Denied';

export interface AuditLogEntry {
  id: number;
  timestamp: string;
  actorUserId: string | null;
  actorUsername: string | null;
  eventType: AuditEventType;
  targetType: string;
  targetId: string | null;
  result: AuditResult;
  details: string | null;
}

export interface AuditLogPage {
  items: AuditLogEntry[];
  page: number;
  pageSize: number;
  totalCount: number;
}

export interface AuditLogFilter {
  eventType?: AuditEventType;
  /** ISO 8601 instants. */
  from?: string;
  to?: string;
  page: number;
}
