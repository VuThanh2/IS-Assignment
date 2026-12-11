import { useEffect, useState, type FormEvent, type KeyboardEvent } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router';
import { APP_NAME, canOpen } from '../../app/navigation';
import { AppLoading } from '../../shared/components/DataStates';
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
  const [showPassword, setShowPassword] = useState(false);
  const [capsLock, setCapsLock] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    document.title = `Sign in · ${APP_NAME}`;
  }, []);

  if (status === 'loading') {
    return <AppLoading />;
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
      setShowPassword(false);
      setSubmitting(false);
    }
  };

  const trackCapsLock = (event: KeyboardEvent<HTMLInputElement>) => setCapsLock(event.getModifierState('CapsLock'));

  const canSubmit = username.trim() !== '' && password !== '' && !submitting;

  return (
    <div className="login-page">
      <aside className="login-aside">
        <div className="login-brand">
          <img src="/favicon.svg" alt="" width={40} height={40} />
          <div>
            <div className="login-title">{APP_NAME}</div>
            <div className="login-caption">Academic records system</div>
          </div>
        </div>
        <div className="login-aside-body">
          <p className="login-aside-lead">Profiles, enrollments and grades, each visible only to the people whose role requires it.</p>
          <p className="login-aside-note">Every sign-in, permission change and refused request is written to the security audit log.</p>
        </div>
      </aside>

      <main className="login-main">
        <div className="login-panel">
          <div className="login-brand login-brand-compact">
            <img src="/favicon.svg" alt="" width={32} height={32} />
            <div className="login-title">{APP_NAME}</div>
          </div>

          <h1 className="login-heading">Sign in</h1>
          <p className="login-intro">Use the account issued to you by the university.</p>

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
              <div className="input-affix">
                <input
                  id="password"
                  type={showPassword ? 'text' : 'password'}
                  value={password}
                  onChange={(event) => setPassword(event.target.value)}
                  onKeyDown={trackCapsLock}
                  onKeyUp={trackCapsLock}
                  onBlur={() => setCapsLock(false)}
                  autoComplete="current-password"
                  maxLength={128}
                  aria-describedby={capsLock ? 'password-caps' : undefined}
                />
                <button
                  type="button"
                  className="input-affix-button"
                  onClick={() => setShowPassword((shown) => !shown)}
                  aria-pressed={showPassword}
                  aria-label={showPassword ? 'Hide password' : 'Show password'}
                  title={showPassword ? 'Hide password' : 'Show password'}
                >
                  {showPassword ? (
                    <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M2 2l12 12M6.6 6.6a2 2 0 0 0 2.8 2.8M4.3 4.4C2.9 5.3 2 6.6 1.5 8c1 2.6 3.6 4.5 6.5 4.5 1.3 0 2.5-.4 3.6-1M7 3.6c.3-.1.7-.1 1-.1 2.9 0 5.5 1.9 6.5 4.5-.3.8-.7 1.5-1.2 2.1" /></svg>
                  ) : (
                    <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M1.5 8C2.5 5.4 5.1 3.5 8 3.5s5.5 1.9 6.5 4.5c-1 2.6-3.6 4.5-6.5 4.5S2.5 10.6 1.5 8z" /><circle cx="8" cy="8" r="2" /></svg>
                  )}
                </button>
              </div>
              {capsLock && <p id="password-caps" className="field-hint field-warning">Caps Lock is on.</p>}
            </div>

            {error && <p className="notice notice-error" role="alert">{error}</p>}

            <button type="submit" className="button button-primary button-block button-large" disabled={!canSubmit}>
              {submitting ? 'Signing in…' : 'Sign in'}
            </button>
          </form>

          <p className="login-footnote">Forgot your password or locked out? Contact the system administrator.</p>
        </div>
      </main>
    </div>
  );
}
