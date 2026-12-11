import { useEffect, useState } from 'react';
import { NavLink, Outlet, useLocation, useNavigate } from 'react-router';
import { useCurrentUser, useAuth } from '../shared/lib/auth-context';
import { errorMessage } from '../shared/lib/api-client';
import { roleLabel } from '../shared/lib/roles';
import { APP_NAME, navItemsFor, pageLabel } from './navigation';
import { NavIcon } from './NavIcon';

export function AppLayout() {
  const user = useCurrentUser();
  const { signOut } = useAuth();
  const navigate = useNavigate();
  const [signingOut, setSigningOut] = useState(false);
  const [signOutError, setSignOutError] = useState<string | null>(null);
  const { pathname } = useLocation();

  useEffect(() => {
    const label = pageLabel(pathname);
    document.title = label ? `${label} · ${APP_NAME}` : APP_NAME;
  }, [pathname]);

  const handleSignOut = async () => {
    setSigningOut(true);
    setSignOutError(null);
    try {
      await signOut();
      navigate('/login', { replace: true });
    } catch (error) {
      setSignOutError(errorMessage(error));
      setSigningOut(false);
    }
  };

  const roles = user.roles.map(roleLabel).join(' · ') || 'No roles';

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <img src="/favicon.svg" alt="" width={30} height={30} />
          <div className="brand-text">
            <span className="brand-name">{APP_NAME}</span>
            <span className="brand-caption">Academic records</span>
          </div>
        </div>

        <nav className="nav" aria-label="Main">
          {navItemsFor(user.roles).map((item) => (
            <NavLink key={item.path} to={item.path} className="nav-link">
              <NavIcon path={item.path} />
              <span>{item.label}</span>
            </NavLink>
          ))}
        </nav>

        <div className="account">
          <div className="account-who">
            <span className="avatar" aria-hidden="true">{initials(user.username)}</span>
            <div className="account-text">
              <div className="account-name">{user.username}</div>
              <div className="account-roles" title={roles}>{roles}</div>
            </div>
          </div>
          <button type="button" className="button button-on-dark button-small account-signout" onClick={handleSignOut} disabled={signingOut}>
            <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M6.5 13.5h-3v-11h3M10 11l3-3-3-3M13 8H6.5" /></svg>
            {signingOut ? 'Signing out…' : 'Sign out'}
          </button>
          {signOutError && <p className="account-error" role="alert">{signOutError}</p>}
        </div>
      </aside>

      <main className="content">
        <Outlet />
      </main>
    </div>
  );
}

function initials(username: string): string {
  const letters = username.replace(/[^a-z0-9]/gi, '');
  return (letters.slice(0, 2) || '?').toUpperCase();
}
