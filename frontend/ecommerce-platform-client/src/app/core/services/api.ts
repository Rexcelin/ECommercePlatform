
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface HealthResponse {
  status: string;
  database: string;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {
  private http = inject(HttpClient);

  private readonly apiUrl = environment.apiUrl;

  endpoint(path: string): string {
    return `${this.apiUrl}/${path.replace(/^\/+/, '')}`;
  }

  isApiRequest(url: string): boolean {
    const apiRoot = this.apiUrl.replace(/\/+$/, '');
    return url === apiRoot || url.startsWith(`${apiRoot}/`);
  }

  getHealth(): Observable<HealthResponse> {
    return this.http.get<HealthResponse>(this.endpoint('health'));
  }
}
