import { api } from '../../shared/lib/api-client';
import type { RoleName } from '../../shared/lib/roles';
import type { CreateUserRequest, PolicyDefinition, User } from './users-roles.types';

const userPath = (id: string) => `/api/users/${encodeURIComponent(id)}`;

export const listUsers = () => api.get<User[]>('/api/users');

export const createUser = (request: CreateUserRequest) => api.post<User>('/api/users', request);

export const disableUser = (id: string) => api.post(`${userPath(id)}/disable`);

export const enableUser = (id: string) => api.post(`${userPath(id)}/enable`);

export const assignRole = (id: string, role: RoleName) => api.post(`${userPath(id)}/roles`, { role });

export const removeRole = (id: string, role: RoleName) =>
  api.delete(`${userPath(id)}/roles/${encodeURIComponent(role)}`);

export const getPolicies = () => api.get<PolicyDefinition[]>('/api/access-control/policies');
