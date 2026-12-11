import type { ReactNode } from 'react';
import { Link, Navigate, useLocation } from 'react-router';
import { useAuth } from '../shared/lib/auth-context';
import { AppLoading } from '../shared/components/DataStates';
import { hasAnyRole, type RoleName } from '../shared/lib/roles';

interface ProtectedRouteProps {
  /** UX only: hides pages the user cannot use. The API is what actually denies access. */
  allowedRoles?: readonly RoleName[];
  children: ReactNode;
}

export function ProtectedRoute({ allowedRoles, children }: ProtectedRouteProps) {
  const { status, user } = useAuth();
  const location = useLocation();

  if (status === 'loading') {
    return <AppLoading />;
  }

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />;
  }

  if (allowedRoles && !hasAnyRole(user.roles, allowedRoles)) {
    return (
      <div className="page-message">
        <p className="page-message-code">403</p>
        <h1>No access</h1>
        <p>Your account doesn't have access to this page. If you think it should, ask a system administrator.</p>
        <Link to="/" className="button button-secondary">Go to start page</Link>
      </div>
    );
  }

  return children;
}
