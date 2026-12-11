import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from './auth';
import { ApiService } from './api';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const api = inject(ApiService);
  const token = inject(AuthService).token();
  if (!token || !api.isApiRequest(request.url) || request.headers.has('Authorization')) {
    return next(request);
  }

  return next(request.clone({
    setHeaders: { Authorization: `Bearer ${token}` },
  }));
};
