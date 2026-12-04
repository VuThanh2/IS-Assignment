import { useState, type FormEvent } from 'react';
import { InlineError } from '../../shared/components/DataStates';
import { Field } from '../../shared/components/Field';
import { ApiError, type FieldErrors } from '../../shared/lib/api-client';
import { toFormErrors } from '../../shared/lib/form-errors';
import { createStudent } from './students.api';
import type { StudentProfile } from './students.types';
import { EMPTY_STUDENT_RECORD, isStudentRecordComplete, toStudentRecordRequest } from './student-form';
import { StudentRecordFields } from './StudentRecordFields';

interface CreateStudentFormProps {
  onCreated: (profile: StudentProfile) => void;
  onCancel: () => void;
}

const FIELDS_BY_CODE = {
  'User.NotFound': 'username',
  'Student.AccountNotStudent': 'username',
  'Student.ProfileAlreadyExists': 'username',
  'Student.StudentCodeTaken': 'studentCode',
};

export function CreateStudentForm({ onCreated, onCancel }: CreateStudentFormProps) {
  const [username, setUsername] = useState('');
  const [record, setRecord] = useState(EMPTY_STUDENT_RECORD);
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    setSaving(true);
    setFieldErrors({});
    setFormError(null);
    try {
      onCreated(await createStudent({ username: username.trim().toLowerCase(), ...toStudentRecordRequest(record) }));
    } catch (error) {
      const { fields, message } = toFormErrors(error, FIELDS_BY_CODE);
      if (error instanceof ApiError && error.code === 'User.NotFound') {
        fields.username = 'No account with this username.';
      }
      setFieldErrors(fields);
      setFormError(message);
      setSaving(false);
    }
  };

  const canSubmit = !saving && username.trim() !== '' && isStudentRecordComplete(record);

  return (
    <form onSubmit={handleSubmit} noValidate>
      <fieldset className="fieldset" disabled={saving}>
        <Field
          label="Account username"
          error={fieldErrors.username}
          hint="The account must already exist and have the Student role."
        >
          {(control) => (
            <input
              {...control}
              value={username}
              onChange={(event) => setUsername(event.target.value)}
              autoCapitalize="none"
              spellCheck={false}
              maxLength={32}
            />
          )}
        </Field>
      </fieldset>
      <StudentRecordFields value={record} onChange={setRecord} errors={fieldErrors} disabled={saving} />
      <InlineError message={formError} />
      <div className="form-actions">
        <button type="button" className="button button-secondary" onClick={onCancel} disabled={saving}>Cancel</button>
        <button type="submit" className="button button-primary" disabled={!canSubmit}>
          {saving ? 'Creating…' : 'Create profile'}
        </button>
      </div>
    </form>
  );
}
