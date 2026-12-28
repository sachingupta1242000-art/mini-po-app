import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { CompanyService, UpdateCompany } from '../company-service';
import { toLogo } from '../logo-image';

// Super Admin yahan client company banata hai. Nayi company ke saath uska Admin bhi banta hai.
@Component({
  selector: 'app-company-form',
  standalone: false,
  styleUrls: ['../../suppliers/supplier-form/supplier-form.css', './company-form.css'],
  templateUrl: './company-form.html',
})
export class CompanyForm implements OnInit {
  private readonly service = inject(CompanyService);
  private readonly router = inject(Router);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly ready = signal(!this.id);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');

  // Preview: purane logo ka URL, ya naye logo ka data URL
  readonly logo = signal<string | null>(null);
  private logoChanged = false;

  private readonly filled = [Validators.required, Validators.pattern(/\S/)];

  readonly form = this.fb.group({
    name: ['', this.filled],
    gstNumber: ['', Validators.pattern(/^\d{2}[A-Z]{5}\d{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/i)],
    phone: ['', Validators.pattern(/^[6-9]\d{9}$/)],
    isActive: [true],
    fullName: ['', this.filled],
    username: ['', this.filled],
    password: ['', [Validators.required, Validators.minLength(8)]],
  });

  ngOnInit() {
    if (!this.id) return;

    // Edit mein Admin ke fields nahi hote
    const { fullName, username, password } = this.form.controls;
    [fullName, username, password].forEach((control) => control.disable());

    this.service.getById(this.id).subscribe({
      next: (c) => {
        this.form.patchValue({ name: c.name, gstNumber: c.gstNumber ?? '', phone: c.phone ?? '', isActive: c.isActive });
        this.logo.set(c.logoUrl);
        this.ready.set(true);
      },
      error: () => this.error.set('companiesError'),
    });
  }

  invalid(name: keyof typeof this.form.controls) {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  async chooseLogo(input: HTMLInputElement) {
    const file = input.files?.[0];
    input.value = ''; // Wahi file dobara chunne par bhi chale
    if (!file) return;

    try {
      this.logo.set(await toLogo(file));
      this.logoChanged = true;
    } catch {
      this.alerts.error('logoError');
    }
  }

  removeLogo() {
    this.logo.set(null);
    this.logoChanged = true;
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { fullName, username, password, ...value } = this.form.getRawValue();
    const company: UpdateCompany = {
      name: value.name.trim(),
      gstNumber: value.gstNumber.toUpperCase() || null,
      phone: value.phone || null,
      isActive: value.isActive,
      // Data URL mein comma ke baad base64 hota hai
      newLogo: this.logoChanged ? (this.logo()?.split(',')[1] ?? null) : null,
      removeLogo: this.logoChanged && !this.logo(),
    };
    const request: Observable<unknown> = this.id
      ? this.service.update(this.id, company)
      : this.service.create({ ...company, admin: { fullName, username, password } });

    this.saving.set(true);
    request.subscribe({
      next: () => {
        const message = this.id ? 'companyUpdated' : 'companyAdded';
        this.alerts.success(message, company.name);
        this.notifications.add(message, company.name);
        this.router.navigate(['/companies']);
      },
      error: (e: HttpErrorResponse) => {
        const duplicate = e.error?.title === 'username' ? 'duplicateUser' : 'duplicateCompany';
        this.alerts.error(e.status === 409 ? duplicate : 'companySaveError');
        this.saving.set(false);
      },
    });
  }
}
