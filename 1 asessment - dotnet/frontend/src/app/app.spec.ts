import { computed, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { Router, provideRouter } from '@angular/router';
import { App } from './app';
import { AuthenticatedUser } from './core/models/user.model';
import { AuthService } from './core/services/auth.service';

describe('App', () => {
  const currentUser = signal<AuthenticatedUser | null>(null);
  const isAuthenticated = computed(() => currentUser() !== null);
  const logout = jasmine.createSpy('logout').and.callFake(() => currentUser.set(null));

  let fixture: ComponentFixture<App>;
  let navigate: jasmine.Spy;

  beforeEach(async () => {
    currentUser.set(null);
    logout.calls.reset();

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter([]),
        { provide: AuthService, useValue: { currentUser, isAuthenticated, logout } },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(App);
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);
  });

  it('renders the brand', () => {
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.brand__name').textContent).toContain(
      'User Library',
    );
  });

  it('hides the navigation while nobody is signed in', () => {
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.app-nav')).toBeNull();
  });

  it('shows the name of the signed in user', () => {
    currentUser.set({ id: 1, name: 'Ada Lovelace', email: 'ada@userlibrary.com' });
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('.app-nav__user').textContent).toContain(
      'Ada Lovelace',
    );
  });

  it('signs the user out and goes to the login page', () => {
    currentUser.set({ id: 1, name: 'Ada Lovelace', email: 'ada@userlibrary.com' });
    fixture.detectChanges();

    fixture.debugElement.query(By.css('.app-nav button')).nativeElement.click();
    fixture.detectChanges();

    expect(logout).toHaveBeenCalled();
    expect(navigate).toHaveBeenCalledWith(['/login']);
    expect(fixture.nativeElement.querySelector('.app-nav')).toBeNull();
  });
});
