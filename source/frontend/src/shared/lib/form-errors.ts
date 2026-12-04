import { ApiError, errorMessage, type FieldErrors } from './api-client';

export interface FormErrors {
  fields: FieldErrors;
  /** Shown for the whole form, only when no field explains the problem. */
  message: string | null;
}

/** `fieldsByCode` puts domain errors such as a taken username under the field they concern. */
export function toFormErrors(error: unknown, fieldsByCode: Record<string, string> = {}): FormErrors {
  if (!(error instanceof ApiError)) {
    return { fields: {}, message: errorMessage(error) };
  }
  const fields = { ...error.fieldErrors };
  const field = error.code ? fieldsByCode[error.code] : undefined;
  if (field) {
    fields[field] = error.message;
  }
  return { fields, message: Object.keys(fields).length > 0 ? null : error.message };
}
