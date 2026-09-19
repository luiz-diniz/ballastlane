// Drops the SQLite file used by the e2e run so every run starts from the seed.
import { rmSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const apiDir = join(dirname(fileURLToPath(import.meta.url)), '..', 'backend', 'src', 'TaskManager.Api');

for (const suffix of ['', '-shm', '-wal']) {
  rmSync(join(apiDir, `taskmanager.e2e.db${suffix}`), { force: true });
}
