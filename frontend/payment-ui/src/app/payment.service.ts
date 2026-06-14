import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

/** Mirrors the backend PaymentInput. Method-specific fields are optional. */
export interface PaymentInput {
  method: string;
  amount: number;
  language: string;
  cardNo?: string;
  nationalId?: string;
  mobileNumber?: string;
  applePayToken?: string;
}

export interface PaymentResponse {
  method: string;
  request: Record<string, unknown>;
}

@Injectable({ providedIn: 'root' })
export class PaymentService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = 'http://localhost:5107/api/payments';

  getMethods(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/methods`);
  }

  createRequest(input: PaymentInput): Observable<PaymentResponse> {
    return this.http.post<PaymentResponse>(this.baseUrl, input);
  }
}
