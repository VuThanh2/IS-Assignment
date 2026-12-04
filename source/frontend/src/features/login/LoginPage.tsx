import { useEffect, useState, type FormEvent } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router';
import { APP_NAME, canOpen } from '../../app/navigation';
import { ApiError, errorMessage } from '../../shared/lib/api-client';
import { useAuth } from '../../shared/lib/auth-context';
import { login } from './login.api';

const INVALID_CREDENTIALS = 'Incorrect username or password.';

export function LoginPage() {
  const { status, sessionExpired, signIn } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    document.title = `Sign in · ${APP_NAME}`;
  }, []);

  if (status === 'loading') {
    return null;
  }
  if (status === 'authenticated') {
    return <Navigate to="/" replace />;
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSubmitting(true);
    setError(null);
    try {
      const user = await login({ username: username.trim(), password });
      signIn(user);
      const from = (location.state as { from?: string } | null)?.from;
      navigate(from && canOpen(from, user.roles) ? from : '/', { replace: true });
    } catch (caught) {
      // 400 here only means a field was empty or too long; it gets the same answer as wrong credentials.
      const isCredentialError = caught instanceof ApiError && (caught.status === 401 || caught.status === 400);
      setError(isCredentialError ? INVALID_CREDENTIALS : errorMessage(caught));
      setPassword('');
      setSubmitting(false);
    }
  };

  const canSubmit = username.trim() !== '' && password !== '' && !submitting;

  return (
    <div className="login-page">
      <div className="login-panel">
        <div className="login-brand">
          <img src="/favicon.svg" alt="" width={36} height={36} />
          <div>
            <div className="login-title">{APP_NAME}</div>
            <div className="login-caption">Academic records system</div>
          </div>
        </div>

        <h1 className="login-heading">Sign in</h1>

        {sessionExpired && !error && (
          <p className="notice notice-info">Your session has ended. Please sign in again.</p>
        )}

        <form onSubmit={handleSubmit} noValidate>
          <div className="field">
            <label className="field-label" htmlFor="username">Username</label>
            <input
              id="username"
              value={username}
              onChange={(event) => setUsername(event.target.value)}
              autoComplete="username"
              autoCapitalize="none"
              spellCheck={false}
              maxLength={64}
              autoFocus
            />
          </div>
          <div className="field">
            <label className="field-label" htmlFor="password">Password</label>
            <input
              id="password"
              type="password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              autoComplete="current-password"
              maxLength={128}
            />
          </div>

          {error && <p className="notice notice-error" role="alert">{error}</p>}

          <button type="submit" className="button button-primary button-block" disabled={!canSubmit}>
            {submitting ? 'Signing in…' : 'Sign in'}
          </button>
        </form>

        <p className="login-footnote">Forgot your password? Contact the system administrator.</p>
      </div>
    </div>
  );
}
