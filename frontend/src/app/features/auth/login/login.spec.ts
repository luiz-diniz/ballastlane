import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { By } from '@angular/platform-browser';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { Login } from './login';

describe('Login', () => {
  let fixture: ComponentFixture<Login>;
  let component: Login;
  let navigate: jasmine.Spy;

  const login = jasmine.createSpy('login');

  function fillForm(email: string, password: string): void {
    component['form'].setValue({ email, password });
  }

  beforeEach(async () => {
    login.calls.reset();
    login.and.returnValue(of({ jwtToken: 'a.b.c' }));

    await TestBed.configureTestingModule({
      imports: [Login],
      providers: [provideRouter([]), { provide: AuthService, useValue: { login } }],
    }).compileComponents();

    fixture = TestBed.createComponent(Login);
    component = fixture.componentInstance;
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);

    fixture.detectChanges();
  });

  it('starts with an empty and invalid form', () => {
    expect(component['form'].getRawValue()).toEqual({ email: '', password: '' });
    expect(component['form'].invalid).toBeTrue();
    expect(component['errorMessage']()).toBeNull();
  });

  it('does not call the api while the form is invalid', () => {
    fillForm('not-an-email', '');

    component['submit']();

    expect(login).not.toHaveBeenCalled();
    expect(component['form'].controls.email.touched).toBeTrue();
    expect(component['form'].controls.password.touched).toBeTrue();
  });

  it('signs in and goes to the library', () => {
    fillForm('ada@userlibrary.com', 'Secret@123');

    component['submit']();

    expect(login).toHaveBeenCalledWith({
      email: 'ada@userlibrary.com',
      password: 'Secret@123',
    });
    expect(navigate).toHaveBeenCalledWith(['/books']);
  });

  it('shows the message returned by the api when the sign in fails', () => {
    login.and.returnValue(
      throwError(
        () => new HttpErrorResponse({ status: 401, error: { detail: 'Invalid credentials.' } }),
      ),
    );

    fillForm('ada@userlibrary.com', 'wrong');

    component['submit']();
    fixture.detectChanges();

    expect(component['errorMessage']()).toBe('Invalid credentials.');
    expect(component['submitting']()).toBeFalse();
    expect(navigate).not.toHaveBeenCalled();
    expect(fixture.nativeElement.querySelector('.alert--error').textContent).toContain(
      'Invalid credentials.',
    );
  });

  it('falls back to its own message when the api gives none', () => {
    login.and.returnValue(throwError(() => new HttpErrorResponse({ status: 401, error: null })));

    fillForm('ada@userlibrary.com', 'wrong');

    component['submit']();

    expect(component['errorMessage']()).toBe('Invalid e-mail or password.');
  });

  it('ignores a second submit while one is in flight', () => {
    fillForm('ada@userlibrary.com', 'Secret@123');

    component['submitting'].set(true);
    component['submit']();

    expect(login).not.toHaveBeenCalled();
  });

  it('reports a field as invalid only once it was touched', () => {
    expect(component['invalid']('email')).toBeFalse();

    component['form'].controls.email.markAsTouched();

    expect(component['invalid']('email')).toBeTrue();

    component['form'].controls.email.setValue('ada@userlibrary.com');

    expect(component['invalid']('email')).toBeFalse();
  });

  it('disables the submit button while signing in', () => {
    const button: HTMLButtonElement = fixture.debugElement.query(
      By.css('button[type="submit"]'),
    ).nativeElement;

    expect(button.disabled).toBeFalse();

    component['submitting'].set(true);
    fixture.detectChanges();

    expect(button.disabled).toBeTrue();
    expect(button.textContent).toContain('Signing in');
  });

  it('shows the field errors in the template once the form was submitted', () => {
    component['submit']();
    fixture.detectChanges();

    const errors: HTMLElement[] = Array.from(
      fixture.nativeElement.querySelectorAll('.field__error'),
    );

    expect(errors.length).toBe(2);
  });
});
