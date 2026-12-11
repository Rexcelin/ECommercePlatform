export type UserRole = 'Admin' | 'Customer';

export interface AuthenticatedUser {
  userId: number;
  name: string;
  email: string;
  role: UserRole | string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
  user: AuthenticatedUser;
}

export interface RegisterRequest {
  name: string;
  email: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}
