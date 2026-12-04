import { hasAnyRole, type RoleName } from '../shared/lib/roles';

export const APP_NAME = 'University Records';

interface NavItem {
  path: string;
  label: string;
  roles: readonly RoleName[];
}

/** Menu entries and the roles that may open them; the API enforces the same rules on its own. */
const NAV_ITEMS: readonly NavItem[] = [
  { path: '/my-records', label: 'My records', roles: ['Student'] },
  { path: '/courses', label: 'Courses', roles: ['Lecturer', 'Registrar'] },
  { path: '/students', label: 'Students', roles: ['Registrar'] },
  { path: '/users', label: 'Users & roles', roles: ['SystemAdministrator', 'SecurityAuditor'] },
  { path: '/audit-log', label: 'Audit log', roles: ['SecurityAuditor'] },
];

export function navItemsFor(roles: readonly RoleName[]): NavItem[] {
  return NAV_ITEMS.filter((item) => hasAnyRole(roles, item.roles));
}

export function rolesFor(path: string): readonly RoleName[] {
  const item = NAV_ITEMS.find((entry) => entry.path === path);
  if (!item) {
    throw new Error(`No navigation entry for ${path}.`);
  }
  return item.roles;
}

export function pageLabel(path: string): string | undefined {
  return NAV_ITEMS.find((item) => belongsTo(path, item.path))?.label;
}

/** Whether a path (including sub-pages such as /students/:id) belongs to a page these roles can open. */
export function canOpen(path: string, roles: readonly RoleName[]): boolean {
  return navItemsFor(roles).some((item) => belongsTo(path, item.path));
}

function belongsTo(path: string, pagePath: string): boolean {
  return path === pagePath || path.startsWith(`${pagePath}/`) || path.startsWith(`${pagePath}?`);
}
