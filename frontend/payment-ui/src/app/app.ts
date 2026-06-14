import { Component, signal, inject, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { PaymentService, PaymentInput, PaymentResponse } from './payment.service';

/**
 * Metadata describing the single method-specific field each payment method needs.
 * Adding a UI field for a new method = one entry here (mirrors the backend's one-line extensibility).
 */
interface MethodField {
  /** Property name on PaymentInput. */
  key: keyof PaymentInput;
  label: string;
  placeholder: string;
}

const METHOD_FIELDS: Record<string, MethodField> = {
  VisaMaster: { key: 'cardNo', label: 'Card Number', placeholder: '4111 1111 1111 1111' },
  Sadad: { key: 'nationalId', label: 'National ID', placeholder: '1098765432' },
  Tabby: { key: 'mobileNumber', label: 'Mobile Number', placeholder: '05XXXXXXXX' },
  ApplePay: { key: 'applePayToken', label: 'ApplePay Token', placeholder: 'tok_...' },
};

@Component({
  selector: 'app-root',
  imports: [FormsModule],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App implements OnInit {
  private readonly paymentService = inject(PaymentService);

  // Async data -> signals.
  protected readonly methods = signal<string[]>([]);
  protected readonly response = signal<PaymentResponse | null>(null);
  protected readonly error = signal<string | null>(null);

  // Form-bound fields -> plain properties for two-way [(ngModel)] binding.
  protected selectedMethod = 'VisaMaster';
  protected fieldValue = '';
  protected amount: number | null = null;
  protected language = 'en';

  ngOnInit(): void {
    this.paymentService.getMethods().subscribe({
      next: (m) => this.methods.set(m),
      error: () => this.error.set('Could not load methods. Is the API running on :5107?'),
    });
  }

  protected currentField(): MethodField {
    return METHOD_FIELDS[this.selectedMethod];
  }

  protected onMethodChange(): void {
    this.fieldValue = '';
    this.response.set(null);
  }

  protected submit(): void {
    this.error.set(null);
    this.response.set(null);

    const input: PaymentInput = {
      method: this.selectedMethod,
      amount: Number(this.amount ?? 0),
      language: this.language,
      [this.currentField().key]: this.fieldValue,
    };

    this.paymentService.createRequest(input).subscribe({
      next: (r) => this.response.set(r),
      error: (e) => this.error.set(e?.message ?? 'Request failed'),
    });
  }

  protected formatJson(value: unknown): string {
    return JSON.stringify(value, null, 2);
  }
}
