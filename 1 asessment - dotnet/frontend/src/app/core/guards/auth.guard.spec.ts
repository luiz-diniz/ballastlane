import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  RouterStateSnapshot,
  UrlTree,
  provideRouter,
} from '@angular/router';
import { AuthService } from '../services/auth.service';
import { authGuard, guestGuard } from './auth.guard';

describe('auth guards', () => {
  let authenticated: boolean;

  function run(guard: typeof authGuard): boolean | UrlTree {
    return TestBed.runInInjectionContext(
      () => guard({} as ActivatedRouteSnapshot, {} as RouterStateSnapshot) as boolean | UrlTree,
    );
  }

  beforeEach(() => {
    authenticated = false;

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { isAuthenticated: () => authenticated } },
      ],
    });
  });

  describe('authGuard', () => {
    it('lets a signed in user through', () => {
      authenticated = true;

      expect(run(authGuard)).toBeTrue();
    });

    it('redirects a signed out user to the login page', () => {
      const result = run(authGuard);

      expect(result instanceof UrlTree).toBeTrue();
      expect((result as UrlTree).toString()).toBe('/login');
    });
  });

  describe('guestGuard', () => {
    it('lets a signed out user through', () => {
      expect(run(guestGuard)).toBeTrue();
    });

    it('redirects a signed in user to the library', () => {
      authenticated = true;

      const result = run(guestGuard);

      expect(result instanceof UrlTree).toBeTrue();
      expect((result as UrlTree).toString()).toBe('/books');
    });
  });
});
