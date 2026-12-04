import { useState } from 'react';
import { ConfirmButton } from '../../shared/components/ConfirmButton';
import { RoleTag } from '../../shared/components/RoleTag';
import { errorMessage } from '../../shared/lib/api-client';
import { conflictsWith, roleLabel, ROLES, type RoleName } from '../../shared/lib/roles';
import { assignRole, disableUser, enableUser, removeRole } from './users-roles.api';
import type { User } from './users-roles.types';

interface UserRowProps {
  user: User;
  isSelf: boolean;
  canManage: boolean;
  onChanged: (user: User) => void;
}

const COLUMN_COUNT = 4;

export function UserRow({ user, isSelf, canManage, onChanged }: UserRowProps) {
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState<string | null>(null);
  // The API refuses changes to one's own account, so there is nothing to offer here.
  const editable = canManage && !isSelf;

  const run = async (action: () => Promise<void>, next: User) => {
    setBusy(true);
    setError(null);
    try {
      await action();
      onChanged(next);
    } catch (caught) {
      setError(errorMessage(caught));
    } finally {
      setBusy(false);
    }
  };

  const assignable = ROLES.filter((role) => !user.roles.includes(role) && !conflictsWith(role, user.roles));

  const addRole = (role: RoleName) =>
    run(() => assignRole(user.id, role), { ...user, roles: ROLES.filter((r) => r === role || user.roles.includes(r)) });

  const dropRole = (role: RoleName) =>
    run(() => removeRole(user.id, role), { ...user, roles: user.roles.filter((r) => r !== role) });

  return (
    <>
      <tr className={user.isActive ? undefined : 'row-muted'}>
        <td>
          <span className="username">{user.username}</span>
          {isSelf && <span className="tag tag-neutral">You</span>}
        </td>
        <td>
          <span className={user.isActive ? 'status status-active' : 'status status-disabled'}>
            {user.isActive ? 'Active' : 'Disabled'}
          </span>
        </td>
        <td>
          <div className="role-list">
            {user.roles.length === 0 && <span className="muted">No roles</span>}
            {user.roles.map((role) =>
              editable ? (
                <span key={role} className={`tag tag-role tag-${role} tag-removable`}>
                  {roleLabel(role)}
                  <button
                    type="button"
                    className="tag-remove"
                    onClick={() => dropRole(role)}
                    disabled={busy}
                    aria-label={`Remove ${roleLabel(role)} from ${user.username}`}
                  >
                    <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M5 5l6 6M11 5l-6 6" /></svg>
                  </button>
                </span>
              ) : (
                <RoleTag key={role} role={role} />
              ),
            )}
            {editable && assignable.length > 0 && (
              <select
                className="role-add"
                value=""
                onChange={(event) => addRole(event.target.value as RoleName)}
                disabled={busy}
                aria-label={`Add a role to ${user.username}`}
              >
                <option value="">+ Add role</option>
                {assignable.map((role) => (
                  <option key={role} value={role}>{roleLabel(role)}</option>
                ))}
              </select>
            )}
          </div>
        </td>
        {canManage && (
          <td className="actions">
            {editable && (user.isActive ? (
              <ConfirmButton
                label="Disable"
                confirmLabel="Confirm disable"
                busy={busy}
                onConfirm={() => run(() => disableUser(user.id), { ...user, isActive: false })}
              />
            ) : (
              <button
                type="button"
                className="button button-secondary button-small"
                onClick={() => run(() => enableUser(user.id), { ...user, isActive: true })}
                disabled={busy}
              >
                {busy ? 'Working…' : 'Enable'}
              </button>
            ))}
          </td>
        )}
      </tr>
      {error && (
        <tr className="row-error">
          <td colSpan={canManage ? COLUMN_COUNT : COLUMN_COUNT - 1}>
            <span role="alert">{error}</span>
          </td>
        </tr>
      )}
    </>
  );
}
