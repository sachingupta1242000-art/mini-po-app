import { Component, OnInit, inject, signal } from '@angular/core';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { Company, CompanyService } from '../company-service';

@Component({
  selector: 'app-company-list',
  standalone: false,
  // Table ka design supplier list wala hi hai
  styleUrls: ['../../suppliers/supplier-list/supplier-list.css', './company-list.css'],
  templateUrl: './company-list.html',
})
export class CompanyList implements OnInit {
  private readonly service = inject(CompanyService);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);

  readonly companies = signal<Company[]>([]);
  readonly loading = signal(true);
  readonly error = signal<TextKey | ''>('');

  // Jis company ka status abhi save ho raha hai
  readonly savingId = signal<number | null>(null);

  ngOnInit() {
    this.service.getAll().subscribe({
      next: (result) => {
        this.companies.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('companiesError');
        this.loading.set(false);
      },
    });
  }

  async toggleActive(company: Company) {
    const isActive = !company.isActive;
    if (!isActive && !(await this.alerts.confirmDeactivate(company.name))) return;

    const { name, gstNumber, phone } = company;
    this.savingId.set(company.id);
    this.service.update(company.id, { name, gstNumber, phone, isActive, newLogo: null, removeLogo: false }).subscribe({
      next: () => {
        this.companies.update((list) => list.map((c) => (c.id === company.id ? { ...c, isActive } : c)));
        this.savingId.set(null);
        const message = isActive ? 'companyActivated' : 'companyDeactivated';
        this.alerts.success(message, name);
        this.notifications.add(message, name);
      },
      error: () => {
        this.savingId.set(null);
        this.alerts.error('companySaveError');
      },
    });
  }
}
