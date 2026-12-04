import { api } from '../../shared/lib/api-client';
import type { CurrentUser } from '../../shared/lib/auth-context';
import type { LoginRequest } from './login.types';

export function login(request: LoginRequest): Promise<CurrentUser> {
  return api.post<CurrentUser>('/api/auth/login', request, { skipUnauthorizedHandler: true });
}
