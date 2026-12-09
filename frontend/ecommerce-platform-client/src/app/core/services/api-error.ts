import { HttpErrorResponse } from '@angular/common/http';

export function getApiErrorMessage(error: unknown, fallback: string): string {
  if (!(error instanceof HttpErrorResponse)) {
    return fallback;
  }

  const body: unknown = error.error;
  if (typeof body === 'object' && body !== null) {
    if ('message' in body && typeof body.message === 'string') {
      return body.message;
    }

    if ('title' in body && typeof body.title === 'string') {
      return body.title;
    }

    if ('errors' in body && typeof body.errors === 'object' && body.errors !== null) {
      const messages = Object.values(body.errors)
        .flatMap((value) => (Array.isArray(value) ? value : []))
        .filter((value): value is string => typeof value === 'string');

      if (messages.length > 0) {
        return messages.join(' ');
      }
    }
  }

  return error.status
    ? `Request failed (${error.status}). Please try again.`
    : fallback;
}
