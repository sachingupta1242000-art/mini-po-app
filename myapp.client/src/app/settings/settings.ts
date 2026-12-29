import { Component, ElementRef, OnInit, computed, inject, signal, viewChild } from '@angular/core';
import { Observable } from 'rxjs';
import Swal from 'sweetalert2';
import { Alerts } from '../alerts';
import { Auth, DataAccess, SessionUser, can } from '../auth/auth';
import { TextKey } from '../i18n/texts';
import { ThemeId, ThemeService, themes } from './theme';
import { SettingsAccess, UserAccess, UserAccessRow, UserAccessService } from './user-access-service';

interface Tab {
  id: 'theme' | 'userAccess' | 'settingsAccess' | 'approvalChain' | 'orderSeries' | 'notificationTemplates'; // Yahi uske text ki key bhi hai
  hint: TextKey;
  icon: string; // SVG path
  allowed: (user: SessionUser) => boolean;
}

// Har tab popup mein khulta hai. Theme sabke liye, access wale tabs sirf Admin ke, baaki Admin baantta hai.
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
  private readonly accessService = inject(UserAccessService);
  private readonly alerts = inject(Alerts);
  readonly theme = inject(ThemeService);

  readonly themes = themes;
  readonly supplierOptions: { value: DataAccess; text: TextKey }[] = [
    { value: 'None', text: 'accessNone' },
    { value: 'Own', text: 'accessOwn' },
    { value: 'All', text: 'accessAll' },
  ];
  readonly orderOptions: { value: DataAccess; text: TextKey }[] = [
    { value: 'None', text: 'accessNone' },
    { value: 'Own', text: 'accessOwnOrders' },
    { value: 'All', text: 'accessAllOrders' },
  ];

  private readonly auth = inject(Auth);

  private readonly allTabs: Tab[] = [
    { id: 'theme', hint: 'themeHint', icon: 'M12 3a9 9 0 1 0 0 18c2 0 2-1.5 1.2-2.5S13 16 15 16h2a4 4 0 0 0 4-4c0-5-4-9-9-9zM7.5 11h.01M10 7.5h.01M14.5 7.5h.01', allowed: can.everyone },
    { id: 'userAccess', hint: 'userAccessHint', icon: 'M9 12a4 4 0 1 0 0-8 4 4 0 0 0 0 8zM2 20c.5-3.5 3-5.5 7-5.5M14 17.5l2.5 2.5 5-5.5', allowed: can.manageAccess },
    { id: 'settingsAccess', hint: 'settingsAccessHint', icon: 'M8 11a4 4 0 1 0 0 8 4 4 0 0 0 0-8zM11 12l9-9M16 7l3 3', allowed: can.manageAccess },
    { id: 'approvalChain', hint: 'approvalChainHint', icon: 'M4 5h6v5H4zM14 14h6v5h-6zM10 7.5h7V14M4 16.5l2 2 4-4', allowed: can.manageApprovals },
    { id: 'orderSeries', hint: 'orderSeriesHint', icon: 'M9 4L7 20M17 4l-2 16M4 9h16M3.5 15h16', allowed: can.manageSeries },
    { id: 'notificationTemplates', hint: 'notificationTemplatesHint', icon: 'M6 9a6 6 0 0 1 12 0c0 6 2 7 2 8H4c0-1 2-2 2-8zM10 21h4', allowed: can.manageNotifications },
  ];
  readonly tabs = computed(() => {
    const user = this.auth.user();
    return user ? this.allTabs.filter((tab) => tab.allowed(user)) : [];
  });

  private readonly dialog = viewChild.required<ElementRef<HTMLDialogElement>>('dialog');
  readonly openTab = signal<Tab | null>(null);

  readonly settingsColumns: { field: keyof SettingsAccess; text: TextKey }[] = [
    { field: 'canManageApprovals', text: 'approvalChain' },
    { field: 'canManageSeries', text: 'orderSeries' },
    { field: 'canManageNotifications', text: 'notificationTemplates' },
  ];

  readonly users = signal<UserAccessRow[]>([]);
  readonly hasNormalUsers = computed(() => this.users().some((u) => u.role === 'User'));
  readonly loading = signal(true);
  readonly error = signal<TextKey | ''>('');
  readonly savingId = signal<number | null>(null);

  ngOnInit() {
    const user = this.auth.user();
    if (!user || !can.manageAccess(user)) return;

    this.accessService.getAll().subscribe({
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

  open(tab: Tab) {
    this.openTab.set(tab);
    this.dialog().nativeElement.showModal();
  }

  close() {
    this.dialog().nativeElement.close();
  }

  // Popup ke andar alert khula ho to Esc sirf alert band kare, popup nahi
  onEscape(event: Event) {
    if (Swal.isVisible() && !Swal.getPopup()?.classList.contains('swal2-toast')) event.preventDefault();
  }

  // Popup ke bahar (kaale hisse par) click karne se band
  onBackdrop(event: MouseEvent) {
    if (event.target === this.dialog().nativeElement) this.close();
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

  setAccess(user: UserAccessRow, field: 'supplierAccess' | 'purchaseOrderAccess', select: HTMLSelectElement) {
    // Save na ho to dropdown purani value par wapas
    this.saveAccess(user, { [field]: select.value as DataAccess }, () => (select.value = user[field]));
  }

  toggleAccess(user: UserAccessRow, field: 'canUseItems' | 'receivesNotifications') {
    this.saveAccess(user, { [field]: !user[field] });
  }

  toggleSetting(user: UserAccessRow, field: keyof SettingsAccess) {
    const { canManageApprovals, canManageSeries, canManageNotifications } = user;
    const access: SettingsAccess = { canManageApprovals, canManageSeries, canManageNotifications, [field]: !user[field] };
    this.save(user, access, this.accessService.updateSettings(user.id, access));
  }

  private saveAccess(user: UserAccessRow, change: Partial<UserAccess>, undo?: () => void) {
    const { supplierAccess, canUseItems, purchaseOrderAccess, receivesNotifications } = user;
    const access: UserAccess = { supplierAccess, canUseItems, purchaseOrderAccess, receivesNotifications, ...change };
    this.save(user, access, this.accessService.update(user.id, access), undo);
  }

  private save(user: UserAccessRow, change: Partial<UserAccessRow>, request: Observable<void>, undo?: () => void) {
    this.savingId.set(user.id);
    request.subscribe({
      next: () => {
        this.users.update((list) => list.map((u) => (u.id === user.id ? { ...u, ...change } : u)));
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
