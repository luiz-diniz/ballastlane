import { defineConfig, devices } from '@playwright/test';

// Deliberately not the default 5000/4200 so an e2e run never collides with —
// or silently reuses — a dev server you already have open.
const API_PORT = 5080;
const APP_PORT = 4280;

const API_URL = `http://localhost:${API_PORT}`;
const APP_URL = `http://localhost:${APP_PORT}`;

/**
 * The e2e suite drives the real stack: the Angular dev server (which proxies
 * /api) in front of the .NET API and its own SQLite file.
 */
export default defineConfig({
  testDir: './tests',
  fullyParallel: false,
  workers: 1,
  retries: process.env['CI'] ? 1 : 0,
  reporter: [['list']],
  use: {
    baseURL: APP_URL,
    trace: 'on-first-retry',
  },
  projects: [{ name: 'chromium', use: { ...devices['Desktop Chrome'] } }],
  webServer: [
    {
      command: `dotnet run --project ../backend/src/TaskManager.Api/TaskManager.Api.csproj --urls ${API_URL}`,
      url: `${API_URL}/health`,
      reuseExistingServer: false,
      timeout: 180_000,
      stdout: 'pipe',
      env: {
        ASPNETCORE_ENVIRONMENT: 'Development',
        ConnectionStrings__Default: 'Data Source=taskmanager.e2e.db',
      },
    },
    {
      command: `npm start -- --port ${APP_PORT}`,
      cwd: '../frontend',
      url: APP_URL,
      reuseExistingServer: false,
      timeout: 180_000,
      stdout: 'pipe',
      env: { API_URL },
    },
  ],
});
