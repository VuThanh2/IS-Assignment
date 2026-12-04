export const ROLES = ['Student', 'Lecturer', 'Registrar', 'SecurityAuditor', 'SystemAdministrator'] as const;

export type RoleName = (typeof ROLES)[number];

const ROLE_LABELS: Record<RoleName, string> = {
  Student: 'Student',
  Lecturer: 'Lecturer',
  Registrar: 'Registrar',
  SecurityAuditor: 'Security Auditor',
  SystemAdministrator: 'System Administrator',
};

export function roleLabel(role: RoleName): string {
  return ROLE_LABELS[role];
}

/** Mirrors the server rule so the UI does not offer a role the server will refuse. */
const CONFLICTING_ROLES: Partial<Record<RoleName, RoleName>> = {
  SystemAdministrator: 'SecurityAuditor',
  SecurityAuditor: 'SystemAdministrator',
};

export function conflictsWith(role: RoleName, held: readonly RoleName[]): boolean {
  const conflicting = CONFLICTING_ROLES[role];
  return conflicting !== undefined && held.includes(conflicting);
}

export function hasAnyRole(held: readonly RoleName[], allowed: readonly RoleName[]): boolean {
  return allowed.some((role) => held.includes(role));
}
