import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    localStorage.clear();

    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('starts logged out when nothing is stored', () => {
    expect(service.isLoggedIn()).toBe(false);
    expect(service.currentUser()).toBeNull();
  });

  it('stores the user after a successful login', () => {
    const user = { id: 1, name: 'Demo User', email: 'demo@taskmanager.local' };

    service.login({ email: user.email, password: 'demo1234' }).subscribe();

    const request = httpMock.expectOne('/api/users/login');
    expect(request.request.method).toBe('POST');
    request.flush(user);

    expect(service.isLoggedIn()).toBe(true);
    expect(service.currentUser()).toEqual(user);
    expect(JSON.parse(localStorage.getItem('taskmanager.user')!)).toEqual(user);
  });

  it('stays logged out when the API rejects the credentials', () => {
    service.login({ email: 'demo@taskmanager.local', password: 'wrong' }).subscribe({
      error: () => undefined,
    });

    httpMock.expectOne('/api/users/login').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(service.isLoggedIn()).toBe(false);
    expect(localStorage.getItem('taskmanager.user')).toBeNull();
  });

  it('clears the stored user on logout', () => {
    const user = { id: 1, name: 'Demo User', email: 'demo@taskmanager.local' };
    service.login({ email: user.email, password: 'demo1234' }).subscribe();
    httpMock.expectOne('/api/users/login').flush(user);

    service.logout();

    expect(service.isLoggedIn()).toBe(false);
    expect(localStorage.getItem('taskmanager.user')).toBeNull();
  });

  it('restores a user persisted by a previous session', () => {
    const user = { id: 3, name: 'Restored', email: 'restored@taskmanager.local' };
    localStorage.setItem('taskmanager.user', JSON.stringify(user));

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    const restored = TestBed.inject(AuthService);
    expect(restored.currentUser()).toEqual(user);

    TestBed.inject(HttpTestingController).verify();
  });

  it('ignores corrupted storage instead of crashing', () => {
    localStorage.setItem('taskmanager.user', 'not json');

    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });

    expect(TestBed.inject(AuthService).currentUser()).toBeNull();
    expect(localStorage.getItem('taskmanager.user')).toBeNull();

    TestBed.inject(HttpTestingController).verify();
  });
});
