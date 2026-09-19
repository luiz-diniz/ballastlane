import { HttpErrorResponse } from '@angular/common/http';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';
import { AuthService } from '../../../core/services/auth.service';
import { PASSWORD_MIN_LENGTH, Register } from './register';

describe('Register', () => {
  let fixture: ComponentFixture<Register>;
  let component: Register;
  let navigate: jasmine.Spy;

  const register = jasmine.createSpy('register');
  const login = jasmine.createSpy('login');

  function fillForm(overrides: Partial<{ name: string; email: string; password: string }> = {}) {
    component['form'].setValue({
      name: 'Ada Lovelace',
      email: 'ada@userlibrary.com',
      password: 'Secret@123',
      ...overrides,
    });
  }

  beforeEach(async () => {
    register.calls.reset();
    login.calls.reset();
    register.and.returnValue(of({ id: 1, name: 'Ada Lovelace', email: 'ada@userlibrary.com' }));
    login.and.returnValue(of({ jwtToken: 'a.b.c' }));

    await TestBed.configureTestingModule({
      imports: [Register],
      providers: [provideRouter([]), { provide: AuthService, useValue: { register, login } }],
    }).compileComponents();

    fixture = TestBed.createComponent(Register);
    component = fixture.componentInstance;
    navigate = spyOn(TestBed.inject(Router), 'navigate').and.resolveTo(true);

    fixture.detectChanges();
  });

  it('starts with an empty and invalid form', () => {
    expect(component['form'].getRawValue()).toEqual({ name: '', email: '', password: '' });
    expect(component['form'].invalid).toBeTrue();
  });

  it(`rejects a password shorter than ${PASSWORD_MIN_LENGTH} characters`, () => {
    fillForm({ password: 'a'.repeat(PASSWORD_MIN_LENGTH - 1) });

    expect(component['form'].controls.password.invalid).toBeTrue();

    component['form'].controls.password.setValue('a'.repeat(PASSWORD_MIN_LENGTH));

    expect(component['form'].controls.password.valid).toBeTrue();
  });

  it('rejects a name longer than 150 characters', () => {
    fillForm({ name: 'a'.repeat(151) });

    expect(component['form'].controls.name.invalid).toBeTrue();
  });

  it('does not call the api while the form is invalid', () => {
    fillForm({ email: 'not-an-email' });

    component['submit']();

    expect(register).not.toHaveBeenCalled();
    expect(component['form'].controls.email.touched).toBeTrue();
  });

  it('creates the account, signs in and goes to the library', () => {
    fillForm();

    component['submit']();

    expect(register).toHaveBeenCalledWith({
      name: 'Ada Lovelace',
      email: 'ada@userlibrary.com',
      password: 'Secret@123',
    });
    expect(login).toHaveBeenCalledWith({
      email: 'ada@userlibrary.com',
      password: 'Secret@123',
    });
    expect(navigate).toHaveBeenCalledWith(['/books']);
  });

  it('does not sign in when creating the account fails', () => {
    register.and.returnValue(
      throwError(
        () =>
          new HttpErrorResponse({
            status: 409,
            error: { detail: 'E-mail already in use.' },
          }),
      ),
    );

    fillForm();

    component['submit']();
    fixture.detectChanges();

    expect(login).not.toHaveBeenCalled();
    expect(navigate).not.toHaveBeenCalled();
    expect(component['errorMessage']()).toBe('E-mail already in use.');
    expect(component['submitting']()).toBeFalse();
    expect(fixture.nativeElement.querySelector('.alert--error').textContent).toContain(
      'E-mail already in use.',
    );
  });

  it('reports a failure of the sign in that follows the account creation', () => {
    login.and.returnValue(throwError(() => new HttpErrorResponse({ status: 500, error: null })));

    fillForm();

    component['submit']();

    expect(component['errorMessage']()).toBe('Could not create your account.');
    expect(navigate).not.toHaveBeenCalled();
  });

  it('ignores a second submit while one is in flight', () => {
    fillForm();

    component['submitting'].set(true);
    component['submit']();

    expect(register).not.toHaveBeenCalled();
  });

  it('reports a field as invalid only once it was touched', () => {
    expect(component['invalid']('name')).toBeFalse();

    component['form'].controls.name.markAsTouched();

    expect(component['invalid']('name')).toBeTrue();
  });
});
