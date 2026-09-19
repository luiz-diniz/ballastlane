import { HttpErrorResponse } from '@angular/common/http';
import { apiErrorMessage } from './api-error';

describe('apiErrorMessage', () => {
  const fallback = 'Something went wrong.';

  it('returns the fallback when the error is not an HttpErrorResponse', () => {
    expect(apiErrorMessage(new Error('boom'), fallback)).toBe(fallback);
    expect(apiErrorMessage(null, fallback)).toBe(fallback);
    expect(apiErrorMessage('offline', fallback)).toBe(fallback);
  });

  it('reports an unreachable server for status 0', () => {
    const error = new HttpErrorResponse({ status: 0 });

    expect(apiErrorMessage(error, fallback)).toBe('Could not reach the server. Is the API running?');
  });

  it('returns the first validation message when the problem details carry errors', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: {
        title: 'One or more validation errors occurred.',
        detail: 'Invalid request.',
        errors: {
          Email: ['The e-mail is not valid.', 'Second message.'],
          Password: ['Too short.'],
        },
      },
    });

    expect(apiErrorMessage(error, fallback)).toBe('The e-mail is not valid.');
  });

  it('skips empty validation entries and keeps looking', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { errors: { Email: [], Password: ['Too short.'] } },
    });

    expect(apiErrorMessage(error, fallback)).toBe('Too short.');
  });

  it('falls back to the detail when every validation entry is empty', () => {
    const error = new HttpErrorResponse({
      status: 400,
      error: { detail: 'Invalid request.', errors: { Email: [] } },
    });

    expect(apiErrorMessage(error, fallback)).toBe('Invalid request.');
  });

  it('prefers the detail over the title', () => {
    const error = new HttpErrorResponse({
      status: 409,
      error: { title: 'Conflict', detail: 'E-mail already in use.' },
    });

    expect(apiErrorMessage(error, fallback)).toBe('E-mail already in use.');
  });

  it('uses the title when there is no detail', () => {
    const error = new HttpErrorResponse({ status: 404, error: { title: 'Not Found' } });

    expect(apiErrorMessage(error, fallback)).toBe('Not Found');
  });

  it('returns the fallback when the body carries no usable message', () => {
    expect(apiErrorMessage(new HttpErrorResponse({ status: 500, error: null }), fallback)).toBe(
      fallback,
    );
    expect(apiErrorMessage(new HttpErrorResponse({ status: 500, error: {} }), fallback)).toBe(
      fallback,
    );
  });
});
