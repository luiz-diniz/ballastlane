import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { authInterceptor } from './auth.interceptor';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let navigate: jasmine.Spy;

  const authService = {
    accessToken: jasmine.createSpy('accessToken'),
    isAuthenticated: jasmine.createSpy('isAuthenticated'),
    logout: jasmine.createSpy('logout'),
  };

  beforeEach(() => {
    authService.accessToken.calls.reset();
    authService.isAuthenticated.calls.reset();
    authService.logout.calls.reset();
    authService.accessToken.and.returnValue(null);
    authService.isAuthenticated.and.returnValue(false);

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
        provideRouter([]),
        { provide: AuthService, useValue: authService },
      ],
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);
  });

  afterEach(() => httpMock.verify());

  it('leaves the request untouched when there is no token', () => {
    http.get('/api/books').subscribe();

    const request = httpMock.expectOne('/api/books');

    expect(request.request.headers.has('Authorization')).toBeFalse();

    request.flush([]);
  });

  it('attaches the bearer token when there is one', () => {
    authService.accessToken.and.returnValue('a.b.c');

    http.get('/api/books').subscribe();

    const request = httpMock.expectOne('/api/books');

    expect(request.request.headers.get('Authorization')).toBe('Bearer a.b.c');

    request.flush([]);
  });

  it('signs the user out and goes to the login page on a 401', () => {
    authService.accessToken.and.returnValue('a.b.c');
    authService.isAuthenticated.and.returnValue(true);

    let status: number | undefined;

    http.get('/api/books').subscribe({ error: (error: { status: number }) => (status = error.status) });

    httpMock
      .expectOne('/api/books')
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(authService.logout).toHaveBeenCalled();
    expect(navigate).toHaveBeenCalledWith(['/login']);
    expect(status).toBe(401);
  });

  it('does not sign out on a 401 when the user is already signed out', () => {
    http.get('/api/books').subscribe({ error: () => undefined });

    httpMock
      .expectOne('/api/books')
      .flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(authService.logout).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
  });

  it('leaves other failures alone', () => {
    authService.isAuthenticated.and.returnValue(true);

    let status: number | undefined;

    http.get('/api/books').subscribe({ error: (error: { status: number }) => (status = error.status) });

    httpMock.expectOne('/api/books').flush(null, { status: 500, statusText: 'Server Error' });

    expect(authService.logout).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
    expect(status).toBe(500);
  });
});
