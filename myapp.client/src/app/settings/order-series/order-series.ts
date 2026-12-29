import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';

interface Series {
  prefix: string;
  suffix: string;
  digits: number;
  nextNumber: number;
}

// Settings page ka hissa: Admin PO number ka format tay karta hai
@Component({
  selector: 'app-order-series',
  standalone: false,
  styleUrls: ['../../suppliers/supplier-form/supplier-form.css', './order-series.css'],
  templateUrl: './order-series.html',
})
export class OrderSeries implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly alerts = inject(Alerts);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly url = '/api/order-series';

  readonly ready = signal(false);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');

  private readonly affix = [Validators.maxLength(15), Validators.pattern(/^[A-Za-z0-9/_. -]*$/)];

  private wholeNumber(max: number) {
    return [Validators.required, Validators.min(1), Validators.max(max), Validators.pattern(/^\d+$/)];
  }

  readonly form = this.fb.group({
    prefix: ['', this.affix],
    suffix: ['', this.affix],
    digits: [4, this.wholeNumber(8)],
    nextNumber: [1, this.wholeNumber(99999999)],
  });

  ngOnInit() {
    this.http.get<Series>(this.url).subscribe({
      next: (series) => {
        this.form.setValue(series);
        this.ready.set(true);
      },
      error: () => this.error.set('serverError'),
    });
  }

  // Server bhi number aise hi banata hai
  preview() {
    const { prefix, suffix, digits, nextNumber } = this.form.getRawValue();
    return prefix.trim() + String(nextNumber).padStart(digits, '0') + suffix.trim();
  }

  save() {
    if (this.form.invalid) return;

    const name = this.preview();
    this.saving.set(true);
    this.http.put<void>(this.url, this.form.getRawValue()).subscribe({
      next: () => {
        this.saving.set(false);
        this.alerts.success('seriesSaved');
      },
      error: (e: HttpErrorResponse) => {
        this.saving.set(false);
        this.alerts.error(e.status === 409 ? 'seriesUsed' : 'seriesError', name);
      },
    });
  }
}
