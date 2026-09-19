import { expect, test } from '@playwright/test';
import { createTask, login, taskRow, uniqueTitle } from './helpers';

test.describe('Task management', () => {
  test.beforeEach(async ({ page }) => {
    await login(page);
  });

  test('shows the seeded tasks', async ({ page }) => {
    await expect(page.getByTestId('task-list')).toBeVisible();
    await expect(page.getByTestId('task-title').filter({ hasText: 'Plan the sprint' })).toBeVisible();
  });

  test('creates a task', async ({ page }) => {
    const title = uniqueTitle('Buy groceries');

    await createTask(page, title, { description: 'Milk, bread and coffee', dueDate: '2026-12-24' });

    const row = taskRow(page, title);
    await expect(row).toBeVisible();
    await expect(row.getByTestId('task-status')).toHaveText('Pending');
    await expect(row.getByTestId('task-due')).toContainText('Dec 24, 2026');
  });

  test('refuses to save a task without a title', async ({ page }) => {
    await page.getByTestId('new-task').click();
    await page.getByTestId('save-task').click();

    await expect(page.getByTestId('title-error')).toBeVisible();
    await expect(page).toHaveURL(/\/tasks\/new$/);
  });

  test('updates a task', async ({ page }) => {
    const title = uniqueTitle('Draft proposal');
    // A completely different title, so the "old row is gone" assertion below
    // cannot match the renamed row by substring.
    const renamed = uniqueTitle('Revised proposal');

    await createTask(page, title);

    await taskRow(page, title).getByTestId('edit-task').click();
    await expect(page.getByTestId('task-title-input')).toHaveValue(title);

    await page.getByTestId('task-title-input').fill(renamed);
    await page.getByTestId('task-status-input').selectOption('1');
    await page.getByTestId('save-task').click();

    await expect(page).toHaveURL(/\/tasks$/);
    await expect(taskRow(page, title)).toHaveCount(0);
    await expect(taskRow(page, renamed).getByTestId('task-status')).toHaveText('In progress');
  });

  test('finishes a task', async ({ page }) => {
    const title = uniqueTitle('Submit timesheet');

    await createTask(page, title);

    const row = taskRow(page, title);
    await row.getByTestId('finish-task').click();

    await expect(row.getByTestId('task-status')).toHaveText('Done');
    await expect(row.getByTestId('finish-task')).toHaveCount(0);
  });

  test('keeps the changes after a reload', async ({ page }) => {
    const title = uniqueTitle('Persisted task');

    await createTask(page, title);
    await page.reload();

    await expect(taskRow(page, title)).toBeVisible();
  });

  test('cancelling the form does not create anything', async ({ page }) => {
    const title = uniqueTitle('Never saved');

    await page.getByTestId('new-task').click();
    await page.getByTestId('task-title-input').fill(title);
    await page.getByTestId('cancel-task').click();

    await expect(page).toHaveURL(/\/tasks$/);
    await expect(taskRow(page, title)).toHaveCount(0);
  });
});
