import { useEffect, useState } from 'react';
import { NavLink, Outlet, useLocation, useNavigate } from 'react-router';
import { useCurrentUser, useAuth } from '../shared/lib/auth-context';
import { errorMessage } from '../shared/lib/api-client';
import { roleLabel } from '../shared/lib/roles';
import { APP_NAME, navItemsFor, pageLabel } from './navigation';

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

  return (
    <div className="shell">
      <aside className="sidebar">
        <div className="brand">
          <img src="/favicon.svg" alt="" width={28} height={28} />
          <span>{APP_NAME}</span>
        </div>

        <nav className="nav" aria-label="Main">
          {navItemsFor(user.roles).map((item) => (
            <NavLink key={item.path} to={item.path} className="nav-link">
              {item.label}
            </NavLink>
          ))}
        </nav>

        <div className="account">
          <div className="account-name">{user.username}</div>
          <div className="account-roles">{user.roles.map(roleLabel).join(' · ') || 'No roles'}</div>
          <button type="button" className="button button-secondary button-small account-signout" onClick={handleSignOut} disabled={signingOut}>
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
