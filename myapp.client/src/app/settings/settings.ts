import { Component, OnInit, inject, signal } from '@angular/core';
import { Alerts } from '../alerts';
import { Auth, SupplierAccess, can } from '../auth/auth';
import { TextKey } from '../i18n/texts';
import { User, UserAccess, UserService } from '../users/user-service';
import { ThemeId, ThemeService, themes } from './theme';

// Theme sabke liye. User access sirf Admin ko dikhta hai.
@Component({
  selector: 'app-settings',
  standalone: false,
  styleUrls: [
    '../suppliers/supplier-list/supplier-list.css', // table
    '../companies/company-list/company-list.css', // switch
    './settings.css',
  ],
  templateUrl: './settings.html',
})
export class Settings implements OnInit {
  private readonly userService = inject(UserService);
  private readonly alerts = inject(Alerts);
  readonly theme = inject(ThemeService);

  readonly themes = themes;
  readonly accessOptions: { value: SupplierAccess; text: TextKey }[] = [
    { value: 'None', text: 'accessNone' },
    { value: 'Own', text: 'accessOwn' },
    { value: 'All', text: 'accessAll' },
  ];

  private readonly me = inject(Auth).user();
  readonly isAdmin = !!this.me && can.users(this.me);

  readonly users = signal<User[]>([]);
  readonly loading = signal(this.isAdmin);
  readonly error = signal<TextKey | ''>('');
  readonly savingId = signal<number | null>(null);

  ngOnInit() {
    if (!this.isAdmin) return;

    this.userService.getAll().subscribe({
      next: (users) => {
        this.users.set(users);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('usersError');
        this.loading.set(false);
      },
    });
  }

  chooseTheme(id: ThemeId) {
    const previous = this.theme.current();
    if (id === previous) return;

    // Color turant badlo. Save na ho to purana wapas.
    this.theme.apply(id);
    this.theme.save(id).subscribe({
      error: () => {
        this.theme.apply(previous);
        this.alerts.error('themeError');
      },
    });
  }

  setSuppliers(user: User, select: HTMLSelectElement) {
    const supplierAccess = select.value as SupplierAccess;
    // Save na ho to dropdown purani value par wapas
    this.saveAccess(user, { supplierAccess, canUseItems: user.canUseItems }, () => (select.value = user.supplierAccess));
  }

  toggleItems(user: User) {
    this.saveAccess(user, { supplierAccess: user.supplierAccess, canUseItems: !user.canUseItems });
  }

  private saveAccess(user: User, access: UserAccess, undo?: () => void) {
    this.savingId.set(user.id);
    this.userService.updateAccess(user.id, access).subscribe({
      next: () => {
        this.users.update((list) => list.map((u) => (u.id === user.id ? { ...u, ...access } : u)));
        this.savingId.set(null);
        this.alerts.success('accessSaved', user.fullName);
      },
      error: () => {
        undo?.();
        this.savingId.set(null);
        this.alerts.error('accessError');
      },
    });
  }
}
