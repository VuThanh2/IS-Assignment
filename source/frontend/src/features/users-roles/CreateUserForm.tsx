import { useState, type FormEvent } from 'react';
import { InlineError } from '../../shared/components/DataStates';
import { Field } from '../../shared/components/Field';
import type { FieldErrors } from '../../shared/lib/api-client';
import { toFormErrors } from '../../shared/lib/form-errors';
import { createUser } from './users-roles.api';
import type { User } from './users-roles.types';

const PASSWORD_MIN_LENGTH = 8;

interface CreateUserFormProps {
  onCreated: (user: User) => void;
  onCancel: () => void;
}

export function CreateUserForm({ onCreated, onCancel }: CreateUserFormProps) {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaving(true);
    setFieldErrors({});
    setFormError(null);
    try {
      onCreated(await createUser({ username: username.trim().toLowerCase(), password }));
    } catch (error) {
      const { fields, message } = toFormErrors(error, { 'User.UsernameTaken': 'username' });
      setFieldErrors(fields);
      setFormError(message);
      setSaving(false);
    }
  };

  const canSubmit = !saving && username.trim() !== '' && password.length >= PASSWORD_MIN_LENGTH;

  return (
    <form onSubmit={handleSubmit} noValidate>
      <fieldset className="fieldset" disabled={saving}>
        <Field label="Username" error={fieldErrors.username} hint="3–32 characters: lowercase letters, digits, dot or underscore.">
          {(control) => (
            <input
              {...control}
              value={username}
              onChange={(event) => setUsername(event.target.value)}
              autoCapitalize="none"
              autoComplete="off"
              spellCheck={false}
              maxLength={32}
            />
          )}
        </Field>
        <Field label="Initial password" error={fieldErrors.password} hint={`At least ${PASSWORD_MIN_LENGTH} characters.`}>
          {(control) => (
            <input
              {...control}
              type={showPassword ? 'text' : 'password'}
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              autoComplete="new-password"
              maxLength={128}
            />
          )}
        </Field>
        <label className="checkbox">
          <input type="checkbox" checked={showPassword} onChange={(event) => setShowPassword(event.target.checked)} />
          Show password
        </label>
      </fieldset>
      <p className="form-note">The account starts without roles. Assign them from the users list.</p>
      <InlineError message={formError} />
      <div className="form-actions">
        <button type="button" className="button button-secondary" onClick={onCancel} disabled={saving}>Cancel</button>
        <button type="submit" className="button button-primary" disabled={!canSubmit}>
          {saving ? 'Creating…' : 'Create account'}
        </button>
      </div>
    </form>
  );
}
