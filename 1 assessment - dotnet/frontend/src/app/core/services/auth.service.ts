import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  AuthRequest,
  AuthResponse,
  AuthenticatedUser,
  CreateUserRequest,
  User,
} from '../models/user.model';

const TOKEN_STORAGE_KEY = 'user-library.token';

interface JwtPayload {
  sub?: string;
  name?: string;
  email?: string;
  exp?: number;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);

  private readonly token = signal<string | null>(readStoredToken());

  readonly currentUser = computed<AuthenticatedUser | null>(() => toUser(this.token()));

  readonly isAuthenticated = computed(() => this.currentUser() !== null);

  register(request: CreateUserRequest): Observable<User> {
    return this.http.post<User>(`${environment.apiUrl}/users`, request);
  }

  login(request: AuthRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/login`, request)
      .pipe(tap((response) => this.storeToken(response.jwtToken)));
  }

  logout(): void {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    this.token.set(null);
  }

  accessToken(): string | null {
    const token = this.token();

    if (token !== null && toUser(token) === null) {
      this.logout();
      return null;
    }

    return token;
  }

  private storeToken(token: string): void {
    localStorage.setItem(TOKEN_STORAGE_KEY, token);
    this.token.set(token);
  }
}

function readStoredToken(): string | null {
  return localStorage.getItem(TOKEN_STORAGE_KEY);
}

function toUser(token: string | null): AuthenticatedUser | null {
  const payload = decodePayload(token);

  if (payload === null || isExpired(payload)) {
    return null;
  }

  const id = Number(payload.sub);

  if (!Number.isInteger(id) || id <= 0) {
    return null;
  }

  return { id, name: payload.name ?? '', email: payload.email ?? '' };
}

function decodePayload(token: string | null): JwtPayload | null {
  if (token === null) {
    return null;
  }

  const segments = token.split('.');

  if (segments.length !== 3) {
    return null;
  }

  try {
    const normalised = segments[1].replace(/-/g, '+').replace(/_/g, '/');
    const decoded = atob(normalised.padEnd(Math.ceil(normalised.length / 4) * 4, '='));

    return JSON.parse(decoded) as JwtPayload;
  } catch {
    return null;
  }
}

function isExpired(payload: JwtPayload): boolean {
  return payload.exp !== undefined && payload.exp * 1000 <= Date.now();
}
