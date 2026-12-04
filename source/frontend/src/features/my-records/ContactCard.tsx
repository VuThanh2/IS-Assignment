import { useState, type FormEvent } from 'react';
import {
  ContactInfoForm,
  toContactDraft,
  toContactInfo,
  type ContactDraft,
} from '../../shared/components/ContactInfoForm';
import { InlineError } from '../../shared/components/DataStates';
import { useToast } from '../../shared/components/Toast';
import type { FieldErrors } from '../../shared/lib/api-client';
import { toFormErrors } from '../../shared/lib/form-errors';
import { updateMyContact } from './my-records.api';
import type { ContactInfo, StudentProfile } from './my-records.types';

interface ContactCardProps {
  profile: StudentProfile;
  onSaved: (contact: ContactInfo) => void;
}

export function ContactCard({ profile, onSaved }: ContactCardProps) {
  const { notify } = useToast();
  const [draft, setDraft] = useState<ContactDraft | null>(null);
  const [fieldErrors, setFieldErrors] = useState<FieldErrors>({});
  const [formError, setFormError] = useState<string | null>(null);
  const [saving, setSaving] = useState(false);

  const startEditing = () => {
    setDraft(toContactDraft(profile.contactInfo));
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
      const updated = await updateMyContact(toContactInfo(draft));
      onSaved(updated);
      setDraft(null);
      notify('Contact details updated');
    } catch (error) {
      const { fields, message } = toFormErrors(error);
      setFieldErrors(fields);
      setFormError(message);
    } finally {
      setSaving(false);
    }
  };

  const { email, phone, address } = profile.contactInfo;

  return (
    <section className="card">
      <div className="card-header">
        <h2>Contact details</h2>
        {!draft && (
          <button type="button" className="button button-secondary button-small" onClick={startEditing}>
            Edit
          </button>
        )}
      </div>

      {draft ? (
        <form onSubmit={handleSubmit} noValidate>
          <ContactInfoForm value={draft} onChange={setDraft} errors={fieldErrors} disabled={saving} />
          <InlineError message={formError} />
          <div className="form-actions">
            <button type="button" className="button button-secondary" onClick={() => setDraft(null)} disabled={saving}>
              Cancel
            </button>
            <button type="submit" className="button button-primary" disabled={saving || draft.email.trim() === ''}>
              {saving ? 'Saving…' : 'Save changes'}
            </button>
          </div>
        </form>
      ) : (
        <dl className="details">
          <dt>Email</dt>
          <dd>{email}</dd>
          <dt>Phone</dt>
          <dd>{phone ?? <span className="muted">Not provided</span>}</dd>
          <dt>Address</dt>
          <dd className="preserve-lines">{address ?? <span className="muted">Not provided</span>}</dd>
        </dl>
      )}
    </section>
  );
}
