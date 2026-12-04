import { describe, expect, it } from 'vitest';
import { ApiError } from './api-client';
import { toFormErrors } from './form-errors';

describe('toFormErrors', () => {
  it('puts a known domain error under its field', () => {
    const error = new ApiError(409, 'Username is already taken.', {}, 'User.UsernameTaken');

    expect(toFormErrors(error, { 'User.UsernameTaken': 'username' })).toEqual({
      fields: { username: 'Username is already taken.' },
      message: null,
    });
  });

  it('shows anything a field cannot explain for the whole form', () => {
    const error = new ApiError(403, "You don't have permission to do that.");

    expect(toFormErrors(error)).toEqual({ fields: {}, message: "You don't have permission to do that." });
  });
});
