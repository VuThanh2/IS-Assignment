import { createContext, use, useCallback, useEffect, useMemo, useRef, useState, type ReactNode } from 'react';
import { api, ApiError, setUnauthorizedListener } from './api-client';
import type { RoleName } from './roles';

export interface CurrentUser {
  id: string;
  username: string;
  roles: RoleName[];
}

type AuthStatus = 'loading' | 'authenticated' | 'anonymous';

interface AuthContextValue {
  status: AuthStatus;
  /** Roles here only drive menus and routes; every permission is enforced by the API. */
  user: CurrentUser | null;
  /** True when the server ended a session the user still had open. */
  sessionExpired: boolean;
  signIn: (user: CurrentUser) => void;
  signOut: () => Promise<void>;
}

const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<CurrentUser | null>(null);
  const [status, setStatus] = useState<AuthStatus>('loading');
  const [sessionExpired, setSessionExpired] = useState(false);
  const userRef = useRef<CurrentUser | null>(null);

  useEffect(() => {
    userRef.current = user;
  }, [user]);

  useEffect(() => {
    let cancelled = false;
    // Also re-issues the CSRF cookie after a page reload.
    api.get<CurrentUser>('/api/auth/me')
      .then((me) => {
        if (!cancelled) {
          setUser(me);
          setStatus('authenticated');
        }
      })
      .catch(() => {
        if (!cancelled) {
          setStatus('anonymous');
        }
      });
    return () => {
      cancelled = true;
    };
  }, []);

  useEffect(() => {
    setUnauthorizedListener(() => {
      if (userRef.current) {
        setSessionExpired(true);
      }
      setUser(null);
      setStatus('anonymous');
    });
    return () => setUnauthorizedListener(null);
  }, []);

  const signIn = useCallback((signedIn: CurrentUser) => {
    setUser(signedIn);
    setStatus('authenticated');
    setSessionExpired(false);
  }, []);

  const signOut = useCallback(async () => {
    try {
      await api.post('/api/auth/logout');
    } catch (error) {
      // Already signed out on the server; anything else is still worth surfacing.
      if (!(error instanceof ApiError && error.status === 401)) {
        throw error;
      }
    }
    setUser(null);
    setStatus('anonymous');
    setSessionExpired(false);
  }, []);

  const value = useMemo(
    () => ({ status, user, sessionExpired, signIn, signOut }),
    [status, user, sessionExpired, signIn, signOut],
  );

  return <AuthContext value={value}>{children}</AuthContext>;
}

export function useAuth(): AuthContextValue {
  const context = use(AuthContext);
  if (!context) {
    throw new Error('useAuth must be used inside AuthProvider.');
  }
  return context;
}

/** For components rendered only behind ProtectedRoute. */
export function useCurrentUser(): CurrentUser {
  const { user } = useAuth();
  if (!user) {
    throw new Error('useCurrentUser requires a signed-in user.');
  }
  return user;
}
