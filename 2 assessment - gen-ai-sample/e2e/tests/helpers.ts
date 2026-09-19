import { Page, expect } from '@playwright/test';

export const DEMO_EMAIL = 'demo@taskmanager.local';
export const DEMO_PASSWORD = 'demo1234';

/** Signs in as the seeded user and waits for the task list. */
export async function login(page: Page): Promise<void> {
  await page.goto('/login');
  await page.getByTestId('email').fill(DEMO_EMAIL);
  await page.getByTestId('password').fill(DEMO_PASSWORD);
  await page.getByTestId('login-submit').click();
  await expect(page).toHaveURL(/\/tasks$/);
}

/** A title that will not collide with other tests or earlier runs. */
export function uniqueTitle(prefix: string): string {
  return `${prefix} ${Date.now()}-${Math.floor(Math.random() * 1000)}`;
}

/** The task row whose title matches exactly. */
export function taskRow(page: Page, title: string) {
  return page.locator('.task').filter({ has: page.getByTestId('task-title').filter({ hasText: title }) });
}

/** Creates a task through the UI and returns to the list. */
export async function createTask(
  page: Page,
  title: string,
  options: { description?: string; dueDate?: string } = {},
): Promise<void> {
  await page.getByTestId('new-task').click();
  await expect(page).toHaveURL(/\/tasks\/new$/);

  await page.getByTestId('task-title-input').fill(title);
  if (options.description) {
    await page.getByTestId('task-description-input').fill(options.description);
  }
  if (options.dueDate) {
    await page.getByTestId('task-due-input').fill(options.dueDate);
  }

  await page.getByTestId('save-task').click();
  await expect(page).toHaveURL(/\/tasks$/);
}
