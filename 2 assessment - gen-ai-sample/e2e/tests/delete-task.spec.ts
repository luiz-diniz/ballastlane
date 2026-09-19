import { expect, test } from '@playwright/test';
import { createTask, login, taskRow, uniqueTitle } from './helpers';

/**
 * Deleting must always go through the confirmation dialog — this is the
 * behaviour the use cases call out explicitly.
 */
test.describe('Deleting a task', () => {
  test.beforeEach(async ({ page }) => {
    await login(page);
  });

  test('asks for confirmation before deleting', async ({ page }) => {
    const title = uniqueTitle('Confirm me');
    await createTask(page, title);

    await taskRow(page, title).getByTestId('delete-task').click();

    await expect(page.getByTestId('confirm-dialog')).toBeVisible();
    await expect(page.getByTestId('confirm-dialog')).toContainText(title);
    // Nothing is gone yet.
    await expect(taskRow(page, title)).toBeVisible();
  });

  test('keeps the task when the dialog is cancelled', async ({ page }) => {
    const title = uniqueTitle('Spared');
    await createTask(page, title);

    await taskRow(page, title).getByTestId('delete-task').click();
    await page.getByTestId('confirm-cancel').click();

    await expect(page.getByTestId('confirm-dialog')).toHaveCount(0);
    await expect(taskRow(page, title)).toBeVisible();

    await page.reload();
    await expect(taskRow(page, title)).toBeVisible();
  });

  test('removes the task when the dialog is accepted', async ({ page }) => {
    const title = uniqueTitle('Doomed');
    await createTask(page, title);

    await taskRow(page, title).getByTestId('delete-task').click();
    await page.getByTestId('confirm-accept').click();

    await expect(page.getByTestId('confirm-dialog')).toHaveCount(0);
    await expect(taskRow(page, title)).toHaveCount(0);

    await page.reload();
    await expect(taskRow(page, title)).toHaveCount(0);
  });
});
