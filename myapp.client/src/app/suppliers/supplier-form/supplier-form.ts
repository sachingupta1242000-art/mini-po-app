import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { SaveSupplier } from '../supplier';
import { SupplierService } from '../supplier-service';

// Add aur Edit dono isi form se hote hain. URL mein id ho to Edit.
@Component({
  selector: 'app-supplier-form',
  standalone: false,
  styleUrl: './supplier-form.css',
  templateUrl: './supplier-form.html',
})
export class SupplierForm implements OnInit {
  private readonly service = inject(SupplierService);
  private readonly router = inject(Router);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly ready = signal(!this.id);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');

  readonly form = this.fb.group({
    name: ['', [Validators.required, Validators.pattern(/\S/), Validators.maxLength(150)]],
    contactPerson: ['', Validators.maxLength(100)],
    phone: ['', [Validators.required, Validators.pattern(/^[6-9]\d{9}$/)]],
    email: ['', [Validators.email, Validators.maxLength(150)]],
    gstNumber: ['', Validators.pattern(/^\d{2}[A-Z]{5}\d{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/i)],
    city: ['', Validators.maxLength(100)],
    isActive: [true],
  });

  ngOnInit() {
    if (!this.id) return;

    this.service.getById(this.id).subscribe({
      next: (s) => {
        if (!s.canEdit) {
          this.error.set('noAccess');
          return;
        }
        this.form.setValue({
          name: s.name,
          contactPerson: s.contactPerson ?? '',
          phone: s.phone,
          email: s.email ?? '',
          gstNumber: s.gstNumber ?? '',
          city: s.city ?? '',
          isActive: s.isActive,
        });
        this.ready.set(true);
      },
      error: () => this.error.set('loadError'),
    });
  }

  invalid(name: keyof typeof this.form.controls) {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const supplier: SaveSupplier = {
      name: value.name.trim(),
      contactPerson: value.contactPerson.trim() || null,
      phone: value.phone,
      email: value.email || null,
      gstNumber: value.gstNumber.toUpperCase() || null,
      city: value.city.trim() || null,
      isActive: value.isActive,
    };

    const request: Observable<unknown> = this.id
      ? this.service.update(this.id, supplier)
      : this.service.create(supplier);

    this.saving.set(true);
    request.subscribe({
      next: () => {
        const message = this.id ? 'supplierUpdated' : 'supplierAdded';
        this.alerts.success(message, supplier.name);
        this.notifications.add(message, supplier.name);
        this.router.navigate(['/suppliers']);
      },
      error: (e: HttpErrorResponse) => {
        this.alerts.error(e.status === 409 ? 'duplicateError' : 'saveError');
        this.saving.set(false);
      },
    });
  }
}
