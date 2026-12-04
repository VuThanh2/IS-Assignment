import { roleLabel, type RoleName } from '../lib/roles';

export function RoleTag({ role }: { role: RoleName }) {
  return <span className={`tag tag-role tag-${role}`}>{roleLabel(role)}</span>;
}
