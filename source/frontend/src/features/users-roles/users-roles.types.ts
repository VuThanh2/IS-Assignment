import type { RoleName } from '../../shared/lib/roles';

export interface User {
  id: string;
  username: string;
  isActive: boolean;
  roles: RoleName[];
}

export interface CreateUserRequest {
  username: string;
  password: string;
}

export interface PolicyDefinition {
  name: string;
  description: string;
  roles: RoleName[];
  scope: string | null;
}
