import { Component, OnInit, inject, signal } from '@angular/core';
import { TextKey } from '../../i18n/texts';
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

  readonly companies = signal<Company[]>([]);
  readonly loading = signal(true);
  readonly error = signal<TextKey | ''>('');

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
}
