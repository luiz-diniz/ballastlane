import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environments/environment';
import { User } from '../models/user.model';
import { AuthService } from './auth.service';

const TOKEN_STORAGE_KEY = 'user-library.token';

function jwt(payload: Record<string, unknown>): string {
  const body = btoa(JSON.stringify(payload))
    .replace(/\+/g, '-')
    .replace(/\//g, '_')
    .replace(/=/g, '');

  return `header.${body}.signature`;
}

function validToken(overrides: Record<string, unknown> = {}): string {
  return jwt({
    sub: '7',
    name: 'Ada Lovelace',
    email: 'ada@userlibrary.com',
    exp: Math.floor(Date.now() / 1000) + 3600,
    ...overrides,
  });
}

describe('AuthService', () => {
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('starts signed out when there is no stored token', () => {
    const service = TestBed.inject(AuthService);

    expect(service.currentUser()).toBeNull();
    expect(service.isAuthenticated()).toBeFalse();
    expect(service.accessToken()).toBeNull();
  });

  it('restores the session from a token already in storage', () => {
    localStorage.setItem(TOKEN_STORAGE_KEY, validToken());

    const service = TestBed.inject(AuthService);

    expect(service.isAuthenticated()).toBeTrue();
    expect(service.currentUser()).toEqual({
      id: 7,
      name: 'Ada Lovelace',
      email: 'ada@userlibrary.com',
    });
  });

  it('posts the new account to the users endpoint', () => {
    const service = TestBed.inject(AuthService);
    const created: User = { id: 3, name: 'Grace', email: 'grace@userlibrary.com' };
    let received: User | undefined;

    service
      .register({ name: 'Grace', email: 'grace@userlibrary.com', password: 'Secret@123' })
      .subscribe((user) => (received = user));

    const request = httpMock.expectOne(`${environment.apiUrl}/users`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      name: 'Grace',
      email: 'grace@userlibrary.com',
      password: 'Secret@123',
    });

    request.flush(created);

    expect(received).toEqual(created);
    expect(service.isAuthenticated()).toBeFalse();
  });

  it('stores the token returned by a successful login', () => {
    const service = TestBed.inject(AuthService);
    const token = validToken();

    service.login({ email: 'ada@userlibrary.com', password: 'Secret@123' }).subscribe();

    const request = httpMock.expectOne(`${environment.apiUrl}/auth/login`);

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({
      email: 'ada@userlibrary.com',
      password: 'Secret@123',
    });

    request.flush({ jwtToken: token });

    expect(localStorage.getItem(TOKEN_STORAGE_KEY)).toBe(token);
    expect(service.accessToken()).toBe(token);
    expect(service.currentUser()?.id).toBe(7);
  });

  it('keeps the previous session when the login fails', () => {
    const service = TestBed.inject(AuthService);

    service.login({ email: 'ada@userlibrary.com', password: 'wrong' }).subscribe({
      error: () => undefined,
    });

    httpMock
      .expectOne(`${environment.apiUrl}/auth/login`)
      .flush({ detail: 'Invalid credentials.' }, { status: 401, statusText: 'Unauthorized' });

    expect(localStorage.getItem(TOKEN_STORAGE_KEY)).toBeNull();
    expect(service.isAuthenticated()).toBeFalse();
  });

  it('clears the token and the session on logout', () => {
    localStorage.setItem(TOKEN_STORAGE_KEY, validToken());

    const service = TestBed.inject(AuthService);

    service.logout();

    expect(localStorage.getItem(TOKEN_STORAGE_KEY)).toBeNull();
    expect(service.currentUser()).toBeNull();
    expect(service.isAuthenticated()).toBeFalse();
  });

  it('defaults the name and the e-mail when the payload omits them', () => {
    localStorage.setItem(TOKEN_STORAGE_KEY, jwt({ sub: '4' }));

    const service = TestBed.inject(AuthService);

    expect(service.currentUser()).toEqual({ id: 4, name: '', email: '' });
  });

  it('treats a token without an expiry as valid', () => {
    localStorage.setItem(TOKEN_STORAGE_KEY, jwt({ sub: '4', exp: undefined }));

    expect(TestBed.inject(AuthService).isAuthenticated()).toBeTrue();
  });

  it('rejects an expired token', () => {
    localStorage.setItem(
      TOKEN_STORAGE_KEY,
      validToken({ exp: Math.floor(Date.now() / 1000) - 1 }),
    );

    const service = TestBed.inject(AuthService);

    expect(service.currentUser()).toBeNull();
    expect(service.isAuthenticated()).toBeFalse();
  });

  it('drops an expired token from storage when it is read', () => {
    localStorage.setItem(
      TOKEN_STORAGE_KEY,
      validToken({ exp: Math.floor(Date.now() / 1000) - 1 }),
    );

    const service = TestBed.inject(AuthService);

    expect(service.accessToken()).toBeNull();
    expect(localStorage.getItem(TOKEN_STORAGE_KEY)).toBeNull();
  });

  it('rejects a token that is not made of three segments', () => {
    localStorage.setItem(TOKEN_STORAGE_KEY, 'not-a-jwt');

    expect(TestBed.inject(AuthService).currentUser()).toBeNull();
  });

  it('rejects a token whose payload is not valid JSON', () => {
    localStorage.setItem(TOKEN_STORAGE_KEY, `header.${btoa('not json')}.signature`);

    expect(TestBed.inject(AuthService).currentUser()).toBeNull();
  });

  for (const sub of ['0', '-1', '1.5', 'abc', '']) {
    it(`rejects the subject "${sub}" because it is not a positive integer`, () => {
      localStorage.setItem(TOKEN_STORAGE_KEY, validToken({ sub }));

      expect(TestBed.inject(AuthService).currentUser()).toBeNull();
    });
  }
});
