import { ContactInfoForm } from '../../shared/components/ContactInfoForm';
import { Field } from '../../shared/components/Field';
import type { FieldErrors } from '../../shared/lib/api-client';
import type { StudentRecordDraft } from './student-form';

interface StudentRecordFieldsProps {
  value: StudentRecordDraft;
  onChange: (value: StudentRecordDraft) => void;
  errors: FieldErrors;
  disabled?: boolean;
}

export function StudentRecordFields({ value, onChange, errors, disabled }: StudentRecordFieldsProps) {
  return (
    <>
      <fieldset className="fieldset field-grid" disabled={disabled}>
        <Field label="Student code" error={errors.studentCode} hint="8 letters or digits">
          {(control) => (
            <input
              {...control}
              value={value.studentCode}
              onChange={(event) => onChange({ ...value, studentCode: event.target.value })}
              maxLength={8}
              autoCapitalize="characters"
              spellCheck={false}
              className="mono uppercase"
            />
          )}
        </Field>
        <Field label="Full name" error={errors.fullName}>
          {(control) => (
            <input
              {...control}
              value={value.fullName}
              onChange={(event) => onChange({ ...value, fullName: event.target.value })}
              maxLength={100}
              autoComplete="off"
            />
          )}
        </Field>
      </fieldset>
      <ContactInfoForm
        value={value.contact}
        onChange={(contact) => onChange({ ...value, contact })}
        errors={errors}
        errorPrefix="contactInfo."
        disabled={disabled}
      />
    </>
  );
}
