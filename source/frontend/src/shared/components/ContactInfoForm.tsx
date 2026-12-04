import type { FieldErrors } from '../lib/api-client';
import type { ContactInfo } from '../lib/student-records.types';
import { Field } from './Field';

export interface ContactDraft {
  email: string;
  phone: string;
  address: string;
}

export const EMPTY_CONTACT: ContactDraft = { email: '', phone: '', address: '' };

export function toContactDraft(contact: ContactInfo): ContactDraft {
  return { email: contact.email, phone: contact.phone ?? '', address: contact.address ?? '' };
}

export function toContactInfo(draft: ContactDraft): ContactInfo {
  return {
    email: draft.email.trim(),
    phone: draft.phone.trim() || null,
    address: draft.address.trim() || null,
  };
}

interface ContactInfoFormProps {
  value: ContactDraft;
  onChange: (value: ContactDraft) => void;
  errors: FieldErrors;
  /** Where the API reports these fields, e.g. `contactInfo.` when nested in a student record. */
  errorPrefix?: string;
  disabled?: boolean;
}

/** Contact fields only; the surrounding form owns submission. */
export function ContactInfoForm({ value, onChange, errors, errorPrefix = '', disabled }: ContactInfoFormProps) {
  const set = (field: keyof ContactDraft) => (event: { target: { value: string } }) =>
    onChange({ ...value, [field]: event.target.value });

  return (
    <fieldset className="fieldset" disabled={disabled}>
      <Field label="Email" error={errors[`${errorPrefix}email`]}>
        {(control) => (
          <input {...control} type="email" value={value.email} onChange={set('email')} autoComplete="email" maxLength={254} required />
        )}
      </Field>
      <Field label="Phone" optional error={errors[`${errorPrefix}phone`]} hint="9–15 digits, may start with +">
        {(control) => (
          <input {...control} type="tel" value={value.phone} onChange={set('phone')} autoComplete="tel" maxLength={16} />
        )}
      </Field>
      <Field label="Address" optional error={errors[`${errorPrefix}address`]}>
        {(control) => (
          <textarea {...control} value={value.address} onChange={set('address')} rows={2} maxLength={200} />
        )}
      </Field>
    </fieldset>
  );
}
