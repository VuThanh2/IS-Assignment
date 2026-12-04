import { Navigate } from 'react-router';
import { useCurrentUser } from '../shared/lib/auth-context';
import { navItemsFor } from './navigation';

export function HomeRedirect() {
  const user = useCurrentUser();
  const [first] = navItemsFor(user.roles);

  if (!first) {
    return (
      <div className="page-message">
        <h1>Welcome, {user.username}</h1>
        <p>Your account has no roles yet. Ask a system administrator to assign one.</p>
      </div>
    );
  }
  return <Navigate to={first.path} replace />;
}
