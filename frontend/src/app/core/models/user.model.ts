export interface User {
  id: number;
  name: string;
  email: string;
}

export interface CreateUserRequest {
  name: string;
  email: string;
  password: string;
}

export interface AuthRequest {
  email: string;
  password: string;
}

export interface AuthResponse {
  jwtToken: string;
}

export interface AuthenticatedUser {
  id: number;
  name: string;
  email: string;
}
