import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest';
import { api, ApiError, setUnauthorizedListener } from './api-client';

const fetchMock = vi.fn<typeof fetch>();

function reply(status: number, problem?: object): Response {
  return problem === undefined
    ? new Response(null, { status })
    : new Response(JSON.stringify(problem), { status, headers: { 'Content-Type': 'application/problem+json' } });
}

function sentHeaders(): Record<string, string> {
  return fetchMock.mock.calls[0][1]?.headers as Record<string, string>;
}

async function failure(promise: Promise<unknown>): Promise<ApiError> {
  const error = await promise.then(() => null, (caught: unknown) => caught);
  expect(error).toBeInstanceOf(ApiError);
  return error as ApiError;
}

beforeEach(() => {
  vi.stubGlobal('fetch', fetchMock);
  vi.stubGlobal('document', { cookie: 'theme=dark; XSRF-TOKEN=abc%2B123' });
});

afterEach(() => {
  vi.unstubAllGlobals();
  fetchMock.mockReset();
  setUnauthorizedListener(null);
});

describe('CSRF token (T27)', () => {
  it('is echoed from the cookie on every write', async () => {
    fetchMock.mockResolvedValue(reply(204));

    await api.put('/api/enrollments/1/grade', { score: 8.5 });

    expect(sentHeaders()['X-XSRF-TOKEN']).toBe('abc+123');
    expect(fetchMock.mock.calls[0][1]?.credentials).toBe('same-origin');
  });

  it('is not sent on reads', async () => {
    fetchMock.mockResolvedValue(new Response('[]', { status: 200 }));

    await api.get('/api/courses');

    expect(sentHeaders()).not.toHaveProperty('X-XSRF-TOKEN');
  });
});

describe('401 responses', () => {
  it('end the session in the app', async () => {
    const onUnauthorized = vi.fn();
    setUnauthorizedListener(onUnauthorized);
    fetchMock.mockResolvedValue(reply(401));

    const error = await failure(api.get('/api/me/profile'));

    expect(error.status).toBe(401);
    expect(onUnauthorized).toHaveBeenCalledOnce();
  });

  it('from the login request are wrong credentials, not an ended session', async () => {
    const onUnauthorized = vi.fn();
    setUnauthorizedListener(onUnauthorized);
    fetchMock.mockResolvedValue(reply(401, { title: 'Invalid username or password.', status: 401 }));

    await failure(api.post('/api/auth/login', { username: 'a', password: 'b' }, { skipUnauthorizedHandler: true }));

    expect(onUnauthorized).not.toHaveBeenCalled();
  });
});

describe('error messages', () => {
  it('show the title of domain errors, which is written for users', async () => {
    fetchMock.mockResolvedValue(reply(409, { title: 'Student code is already in use.', code: 'Student.StudentCodeTaken' }));

    const error = await failure(api.put('/api/students/1', {}));

    expect(error.message).toBe('Student code is already in use.');
    expect(error.code).toBe('Student.StudentCodeTaken');
  });

  it('never show server text that is not a domain error', async () => {
    fetchMock.mockResolvedValue(reply(500, { title: 'Npgsql.PostgresException: relation "users"', detail: 'at Program.Main' }));

    const error = await failure(api.get('/api/users'));

    expect(error.message).toBe('Something went wrong. Please try again.');
  });

  it('keep the first message of each invalid field', async () => {
    fetchMock.mockResolvedValue(reply(400, { errors: { 'contactInfo.email': ['Email is not valid.', 'Too long.'] } }));

    const error = await failure(api.put('/api/me/contact', {}));

    expect(error.fieldErrors).toEqual({ 'contactInfo.email': 'Email is not valid.' });
  });

  it('report an unreachable server', async () => {
    fetchMock.mockRejectedValue(new TypeError('Failed to fetch'));

    const error = await failure(api.get('/api/courses'));

    expect(error.status).toBe(0);
    expect(error.message).toMatch(/Unable to reach the server/);
  });
});
