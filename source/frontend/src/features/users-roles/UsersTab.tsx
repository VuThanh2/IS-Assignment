import { useCallback, useState } from 'react';
import { EmptyState, LoadError, Loading } from '../../shared/components/DataStates';
import { Modal } from '../../shared/components/Modal';
import { useToast } from '../../shared/components/Toast';
import { useCurrentUser } from '../../shared/lib/auth-context';
import { useAsyncData } from '../../shared/lib/use-async-data';
import { CreateUserForm } from './CreateUserForm';
import { listUsers } from './users-roles.api';
import type { User } from './users-roles.types';
import { UserRow } from './UserRow';

export function UsersTab() {
  const currentUser = useCurrentUser();
  const { notify } = useToast();
  const users = useAsyncData(useCallback(() => listUsers(), []));
  const [filter, setFilter] = useState('');
  const [creating, setCreating] = useState(false);
  const canManage = currentUser.roles.includes('SystemAdministrator');

  const replaceUser = (changed: User) =>
    users.update((current) => current.map((user) => (user.id === changed.id ? changed : user)));

  const handleCreated = (created: User) => {
    users.update((current) => [...current, created].sort((a, b) => a.username.localeCompare(b.username)));
    setCreating(false);
    setFilter('');
    notify(`Account “${created.username}” created`);
  };

  const needle = filter.trim().toLowerCase();
  const visible = users.data?.filter((user) => user.username.includes(needle)) ?? [];

  return (
    <>
      <div className="toolbar">
        <div className="search-bar toolbar-search">
          <svg className="search-icon" viewBox="0 0 16 16" aria-hidden="true"><circle cx="7" cy="7" r="4.5" /><path d="M10.5 10.5 14 14" /></svg>
          <input
            type="search"
            className="search-input"
            value={filter}
            onChange={(event) => setFilter(event.target.value)}
            placeholder="Filter by username"
            aria-label="Filter users by username"
          />
        </div>
        {users.data && (
          <span className="toolbar-count muted tabular">
            {needle ? `${visible.length} of ${users.data.length}` : users.data.length} {users.data.length === 1 ? 'account' : 'accounts'}
          </span>
        )}
        {canManage && (
          <button type="button" className="button button-primary" onClick={() => setCreating(true)}>
            <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M8 3.5v9M3.5 8h9" /></svg>
            New account
          </button>
        )}
      </div>

      <section className="card card-flush">
        {users.error ? (
          <LoadError error={users.error} onRetry={users.reload} />
        ) : !users.data ? (
          <Loading />
        ) : visible.length === 0 ? (
          <EmptyState>{needle ? 'No usernames match this filter.' : 'No accounts yet.'}</EmptyState>
        ) : (
          <div className="table-wrap">
            <table className="table">
              <thead>
                <tr>
                  <th scope="col">Username</th>
                  <th scope="col">Status</th>
                  <th scope="col">Roles</th>
                  {canManage && <th scope="col"><span className="visually-hidden">Actions</span></th>}
                </tr>
              </thead>
              <tbody>
                {visible.map((user) => (
                  <UserRow
                    key={user.id}
                    user={user}
                    isSelf={user.id === currentUser.id}
                    canManage={canManage}
                    onChanged={replaceUser}
                  />
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>

      {canManage && (
        <Modal title="New account" open={creating} onClose={() => setCreating(false)}>
          <CreateUserForm onCreated={handleCreated} onCancel={() => setCreating(false)} />
        </Modal>
      )}
    </>
  );
}
