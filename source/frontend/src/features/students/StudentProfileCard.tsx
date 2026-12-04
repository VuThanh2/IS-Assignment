import { useState, type FormEvent } from 'react';
import { InlineError } from '../../shared/components/DataStates';
import { useToast } from '../../shared/components/Toast';
import type { FieldErrors } from '../../shared/lib/api-client';
import { toFormErrors } from '../../shared/lib/form-errors';
import { updateStudent } from './students.api';
import type { StudentProfile } from './students.types';
import { isStudentRecordComplete, toStudentRecordDraft, toStudentRecordRequest, type StudentRecordDraft } from './student-form';
import { StudentRecordFields } from './StudentRecordFields';

interface StudentProfileCardProps {
  profile: StudentProfile;
  onSaved: (profile: StudentProfile) => void;
}

export function StudentProfileCard({ profile, onSaved }: StudentProfileCardProps) {
  const { notify } = useToast();
  const [draft, setDraft] = useState<StudentRecordDraft | null>(null);
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const startEditing = () => {
    setDraft(toStudentRecordDraft(profile));
    setFieldErrors({});
    setFormError(null);
  };

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault();
    if (!draft) {
      return;
    }
    setSaving(true);
    setFieldErrors({});
    setFormError(null);
    try {
      onSaved(await updateStudent(profile.id, toStudentRecordRequest(draft)));
      setDraft(null);
      notify('Student profile updated');
    } catch (error) {
      const { fields, message } = toFormErrors(error, { 'Student.StudentCodeTaken': 'studentCode' });
      setFieldErrors(fields);
      setFormError(message);
    } finally {
      setSaving(false);
    }
  };

  const { contactInfo } = profile;

  return (
    <section className="card">
      <div className="card-header">
        <h2>Profile</h2>
        {!draft && (
          <button type="button" className="button button-secondary button-small" onClick={startEditing}>Edit</button>
        )}
      </div>

      {draft ? (
        <form onSubmit={handleSubmit} noValidate>
          <StudentRecordFields value={draft} onChange={setDraft} errors={fieldErrors} disabled={saving} />
          <InlineError message={formError} />
          <div className="form-actions">
            <button type="button" className="button button-secondary" onClick={() => setDraft(null)} disabled={saving}>
              Cancel
            </button>
            <button type="submit" className="button button-primary" disabled={saving || !isStudentRecordComplete(draft)}>
              {saving ? 'Saving…' : 'Save changes'}
            </button>
          </div>
        </form>
      ) : (
        <dl className="details">
          <dt>Student code</dt>
          <dd className="mono">{profile.studentCode}</dd>
          <dt>Full name</dt>
          <dd>{profile.fullName}</dd>
          <dt>Account</dt>
          <dd>{profile.username}</dd>
          <dt>Email</dt>
          <dd>{contactInfo.email}</dd>
          <dt>Phone</dt>
          <dd>{contactInfo.phone ?? <span className="muted">Not provided</span>}</dd>
          <dt>Address</dt>
          <dd className="preserve-lines">{contactInfo.address ?? <span className="muted">Not provided</span>}</dd>
        </dl>
      )}
    </section>
  );
}
