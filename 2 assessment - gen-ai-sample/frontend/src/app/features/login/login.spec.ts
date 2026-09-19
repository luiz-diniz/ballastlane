import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { vi } from 'vitest';
import { LoginComponent } from './login';

/** Stubs Router.navigate so the specs can assert on it without real routing. */
function spyOnNavigate() {
  return vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
}

describe('LoginComponent', () => {
  let httpMock: HttpTestingController;
  let navigate: ReturnType<typeof spyOnNavigate>;

  beforeEach(async () => {
    localStorage.clear();

    await TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    httpMock = TestBed.inject(HttpTestingController);
    navigate = spyOnNavigate();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  async function setup() {
    const fixture = TestBed.createComponent(LoginComponent);
    await fixture.whenStable();
    return fixture;
  }

  it('pre-fills the demo credentials', async () => {
    const fixture = await setup();
    const email = fixture.nativeElement.querySelector('[data-testid="email"]') as HTMLInputElement;

    expect(email.value).toBe('demo@taskmanager.local');
  });

  it('navigates to /tasks after a successful login', async () => {
    const fixture = await setup();

    fixture.nativeElement.querySelector('[data-testid="login-submit"]').click();

    httpMock
      .expectOne('/api/users/login')
      .flush({ id: 1, name: 'Demo User', email: 'demo@taskmanager.local' });
    await fixture.whenStable();

    expect(navigate).toHaveBeenCalledWith(['/tasks']);
  });

  it('shows an error and stays put when the credentials are rejected', async () => {
    const fixture = await setup();

    fixture.nativeElement.querySelector('[data-testid="login-submit"]').click();

    httpMock
      .expectOne('/api/users/login')
      .flush(null, { status: 401, statusText: 'Unauthorized' });
    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('[data-testid="login-error"]').textContent).toContain(
      'Invalid email or password.',
    );
    expect(navigate).not.toHaveBeenCalled();
  });

  it('does not call the API when the form is invalid', async () => {
    const fixture = await setup();
    const email = fixture.nativeElement.querySelector('[data-testid="email"]') as HTMLInputElement;

    email.value = '';
    email.dispatchEvent(new Event('input'));
    await fixture.whenStable();

    fixture.nativeElement.querySelector('[data-testid="login-submit"]').click();

    httpMock.expectNone('/api/users/login');
  });
});
