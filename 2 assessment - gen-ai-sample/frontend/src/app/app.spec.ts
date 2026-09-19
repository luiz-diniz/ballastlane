import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { vi } from 'vitest';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    localStorage.clear();

    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    }).compileComponents();

    // No routes are registered here, so keep navigation out of the way.
    vi.spyOn(TestBed.inject(Router), 'navigate').mockResolvedValue(true);
  });

  afterEach(() => localStorage.clear());

  it('should create the app', () => {
    expect(TestBed.createComponent(App).componentInstance).toBeTruthy();
  });

  it('hides the header while nobody is signed in', async () => {
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    expect((fixture.nativeElement as HTMLElement).querySelector('[data-testid="current-user"]')).toBeNull();
  });

  it('shows the signed-in user and a sign-out button', async () => {
    localStorage.setItem(
      'taskmanager.user',
      JSON.stringify({ id: 1, name: 'Demo User', email: 'demo@taskmanager.local' }),
    );

    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();

    const element = fixture.nativeElement as HTMLElement;
    expect(element.querySelector('[data-testid="current-user"]')?.textContent).toContain('Demo User');

    element.querySelector<HTMLButtonElement>('[data-testid="logout"]')!.click();
    await fixture.whenStable();

    expect(element.querySelector('[data-testid="current-user"]')).toBeNull();
    expect(localStorage.getItem('taskmanager.user')).toBeNull();
  });
});
