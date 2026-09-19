import { expect, test } from '@playwright/test';
import { DEMO_EMAIL, DEMO_PASSWORD, login } from './helpers';

test.describe('Authentication', () => {
  test('redirects an anonymous visitor to the login page', async ({ page }) => {
    await page.goto('/tasks');

    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByTestId('email')).toBeVisible();
  });

  test('rejects wrong credentials', async ({ page }) => {
    await page.goto('/login');
    await page.getByTestId('password').fill('definitely-wrong');
    await page.getByTestId('login-submit').click();

    await expect(page.getByTestId('login-error')).toHaveText('Invalid email or password.');
    await expect(page).toHaveURL(/\/login$/);
  });

  test('logs in with the seeded demo user and signs out again', async ({ page }) => {
    await page.goto('/login');
    await page.getByTestId('email').fill(DEMO_EMAIL);
    await page.getByTestId('password').fill(DEMO_PASSWORD);
    await page.getByTestId('login-submit').click();

    await expect(page).toHaveURL(/\/tasks$/);
    await expect(page.getByTestId('current-user')).toHaveText('Demo User');

    await page.getByTestId('logout').click();

    await expect(page).toHaveURL(/\/login$/);
    await expect(page.getByTestId('current-user')).toHaveCount(0);
  });

  test('keeps the session across a reload', async ({ page }) => {
    await login(page);

    await page.reload();

    await expect(page).toHaveURL(/\/tasks$/);
    await expect(page.getByTestId('current-user')).toHaveText('Demo User');
  });
});
