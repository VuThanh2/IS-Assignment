import { api, toQuery } from '../../shared/lib/api-client';
import type { AuditLogFilter, AuditLogPage } from './audit-log.types';

export const listAuditLogs = (filter: AuditLogFilter) =>
  api.get<AuditLogPage>(`/api/audit-logs${toQuery({ ...filter })}`);
