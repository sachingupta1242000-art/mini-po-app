import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Alerts } from '../../alerts';
import { Auth } from '../../auth/auth';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { Supplier } from '../supplier';
import { SupplierService } from '../supplier-service';

@Component({
  selector: 'app-supplier-list',
  standalone: false,
  styleUrl: './supplier-list.css',
  templateUrl: './supplier-list.html',
})
export class SupplierList implements OnInit {
  private readonly service = inject(SupplierService);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);

  // Jise saare suppliers dikhte hain, use ye bhi dikhao ki kisne joda
  readonly showOwner = inject(Auth).user()?.supplierAccess === 'All';

  readonly suppliers = signal<Supplier[]>([]);
  readonly loading = signal(false);
  readonly error = signal<TextKey | ''>('');

  ngOnInit() {
    this.load();
  }

  load(search = '') {
    this.loading.set(true);
    this.error.set('');

    this.service.getAll(search).subscribe({
      next: (result) => {
        this.suppliers.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('listError');
        this.loading.set(false);
      },
    });
  }

  async remove(supplier: Supplier) {
    if (!(await this.alerts.confirmDelete(supplier.name))) return;

    this.service.delete(supplier.id).subscribe({
      next: () => {
        this.suppliers.update((list) => list.filter((s) => s.id !== supplier.id));
        this.alerts.success('supplierDeleted', supplier.name);
        this.notifications.add('supplierDeleted', supplier.name);
      },
      error: (e: HttpErrorResponse) => this.alerts.error(e.status === 409 ? 'inUseError' : 'deleteError', supplier.name),
    });
  }
}
