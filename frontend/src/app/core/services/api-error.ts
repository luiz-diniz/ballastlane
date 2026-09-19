import { HttpErrorResponse } from '@angular/common/http';

interface ProblemDetails {
  title?: string;
  detail?: string;
  errors?: Record<string, string[]>;
}

export function apiErrorMessage(error: unknown, fallback: string): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  if (error.status === 0) {
    return 'Could not reach the server. Is the API running?';
  }

  const problem = error.error as ProblemDetails | null;

  const validationMessage = firstValidationMessage(problem);

  return validationMessage ?? problem?.detail ?? problem?.title ?? fallback;
}

function firstValidationMessage(problem: ProblemDetails | null): string | null {
  if (!problem?.errors) {
    return null;
  }

  for (const messages of Object.values(problem.errors)) {
    if (messages.length > 0) {
      return messages[0];
    }
  }

  return null;
}
