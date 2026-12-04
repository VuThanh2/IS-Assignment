import type { ReactNode } from 'react';
import { Navigate, useLocation } from 'react-router';
import { useAuth } from '../shared/lib/auth-context';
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
    return null;
  }

  if (!user) {
    return <Navigate to="/login" replace state={{ from: location.pathname + location.search }} />;
  }

  if (allowedRoles && !hasAnyRole(user.roles, allowedRoles)) {
    return (
      <div className="page-message">
        <h1>No access</h1>
        <p>Your account doesn't have access to this page.</p>
      </div>
    );
  }

  return children;
}
