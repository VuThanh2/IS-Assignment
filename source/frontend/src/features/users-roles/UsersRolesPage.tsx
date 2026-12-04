import { useSearchParams } from 'react-router';
import { PageHeader } from '../../shared/components/PageHeader';
import { useCurrentUser } from '../../shared/lib/auth-context';
import { PermissionsTab } from './PermissionsTab';
import { UsersTab } from './UsersTab';

const TABS = [
  { id: 'users', label: 'Users' },
  { id: 'permissions', label: 'Role permissions' },
] as const;

type TabId = (typeof TABS)[number]['id'];

export function UsersRolesPage() {
  const user = useCurrentUser();
  const [searchParams, setSearchParams] = useSearchParams();
  const tab: TabId = searchParams.get('tab') === 'permissions' ? 'permissions' : 'users';
  const isAdmin = user.roles.includes('SystemAdministrator');

  return (
    <>
      <PageHeader
        title="Users & roles"
        subtitle={isAdmin ? 'Manage accounts and the roles they hold.' : 'Accounts, role assignments and what each role may do. Read-only.'}
      />

      <div className="tabs" role="tablist" aria-label="Users and roles">
        {TABS.map((item) => (
          <button
            key={item.id}
            type="button"
            role="tab"
            id={`tab-${item.id}`}
            aria-selected={tab === item.id}
            aria-controls={`panel-${item.id}`}
            className="tab"
            onClick={() => setSearchParams(item.id === 'users' ? {} : { tab: item.id }, { replace: true })}
          >
            {item.label}
          </button>
        ))}
      </div>

      <div role="tabpanel" id={`panel-${tab}`} aria-labelledby={`tab-${tab}`}>
        {tab === 'users' ? <UsersTab /> : <PermissionsTab />}
      </div>
    </>
  );
}
