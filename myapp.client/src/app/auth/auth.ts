import { HttpClient, HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { firstValueFrom, retry, tap } from 'rxjs';
import { Alerts } from '../alerts';
import { TextKey } from '../i18n/texts';
import { Notifications } from '../notifications';
import { ThemeService } from '../settings/theme';

export type Role = 'SuperAdmin' | 'Admin' | 'User';

export const roleTexts: Record<Role, TextKey> = {
  SuperAdmin: 'roleSuperAdmin',
  Admin: 'roleAdmin',
  User: 'roleUser',
};

// Login kiya hua user. Super Admin ki companyName null hoti hai.
export interface SessionUser {
  id: number;
  username: string;
  fullName: string;
  role: Role;
  companyName: string | null;
  logoUrl: string | null;
  supplierAccess: DataAccess;
  canUseItems: boolean;
  purchaseOrderAccess: DataAccess;
  isApprover: boolean;
  pendingApprovals: number;
  receivesNotifications: boolean;
  canManageApprovals: boolean;
  canManageSeries: boolean;
  canManageNotifications: boolean;
  theme: string | null;
}

// Own: sirf apne, All: company ke saare dekh sakta hai, None: page band
export type DataAccess = 'Own' | 'All' | 'None';

// Kaun sa page kise dikhega. Menu aur route guard dono yahi use karte hain.
export const can = {
  companies: (user: SessionUser) => user.role === 'SuperAdmin',
  suppliers: (user: SessionUser) => user.supplierAccess !== 'None',
  items: (user: SessionUser) => user.canUseItems,
  createOrders: (user: SessionUser) => user.purchaseOrderAccess !== 'None',
  // Approver ko list dikhti hai, chahe wo khud PO na bana sake
  orders: (user: SessionUser) => user.purchaseOrderAccess !== 'None' || user.isApprover,
  users: (user: SessionUser) => user.role === 'Admin',
  // Settings page ke tabs
  manageAccess: (user: SessionUser) => user.role === 'Admin',
  manageApprovals: (user: SessionUser) => user.canManageApprovals,
  manageSeries: (user: SessionUser) => user.canManageSeries,
  manageNotifications: (user: SessionUser) => user.canManageNotifications,
  // Bell sirf Admin aur uske chune hue users ko
  notifications: (user: SessionUser) => user.receivesNotifications,
  everyone: () => true,
};

interface AuthStatus {
  setupNeeded: boolean;
  user: SessionUser | null;
}

@Injectable({ providedIn: 'root' })
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly notifications = inject(Notifications);
  private readonly theme = inject(ThemeService);

  readonly user = signal<SessionUser | null>(null);
  readonly setupNeeded = signal(false);
  readonly serverDown = signal(false);
  readonly ready = signal(false);

  // Login ke baad pehla page
  homeUrl() {
    const user = this.user();
    if (!user) return '/login';
    if (can.companies(user)) return '/companies';
    if (can.suppliers(user)) return '/suppliers';
    if (can.items(user)) return '/items';
    return can.orders(user) ? '/purchase-orders' : '/settings';
  }

  private setUser(user: SessionUser) {
    this.user.set(user);
    this.theme.apply(user.theme);
  }

  // App khulte hi server se poochta hai ki kaun login hai.
  // API start ho rahi ho to 20 second tak dobara try karta hai.
  async load() {
    try {
      const status = await firstValueFrom(
        this.http.get<AuthStatus>('/api/auth/status').pipe(retry({ count: 10, delay: 2000 }))
      );
      if (status.user) this.setUser(status.user);
      else this.user.set(null);
      this.setupNeeded.set(status.setupNeeded);
      this.serverDown.set(false);
    } catch {
      this.serverDown.set(true);
    }
    this.ready.set(true);
  }

  login(username: string, password: string) {
    return this.http.post<SessionUser>('/api/auth/login', { username, password }).pipe(
      tap((u) => {
        this.notifications.reset();
        this.setUser(u);
      })
    );
  }

  setup(fullName: string, username: string, password: string) {
    return this.http.post<SessionUser>('/api/auth/setup', { fullName, username, password }).pipe(
      tap((u) => {
        this.setUser(u);
        this.setupNeeded.set(false);
      })
    );
  }

  logout() {
    return this.http.post<void>('/api/auth/logout', {}).pipe(
      tap(() => {
        this.user.set(null);
        this.notifications.reset();
      })
    );
  }
}

// Login na ho to login page. Access na ho to us user ke home page par.
// Asli suraksha API par hai, ye sirf page chhupata hai.
export const allow = (check: (user: SessionUser) => boolean): CanActivateFn => async () => {
  const auth = inject(Auth);
  const router = inject(Router);
  if (!auth.ready()) await auth.load();
  const user = auth.user();
  if (!user) return router.createUrlTree(['/login']);
  return check(user) ? true : router.createUrlTree([auth.homeUrl()]);
};

// Login page: pehle se login ho to seedha home page par
export const guestGuard: CanActivateFn = async () => {
  const auth = inject(Auth);
  const router = inject(Router);
  if (!auth.ready()) await auth.load();
  return auth.user() ? router.createUrlTree([auth.homeUrl()]) : true;
};

// 401: login ka time khatam, login page par le jata hai
// 403: Admin ne access badal diya, menu taaza karke home page par le jata hai
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(Auth);
  const router = inject(Router);
  const alerts = inject(Alerts);
  return next(request).pipe(
    tap({
      error: (e: HttpErrorResponse) => {
        if (request.url.startsWith('/api/auth/')) return;
        if (e.status === 401) {
          auth.user.set(null);
          router.navigate(['/login']);
        }
        if (e.status === 403) {
          auth
            .load()
            .then(() => router.navigate([auth.homeUrl()]))
            .then(() => {
              // Settings ka popup khula ho to pehle band, warna message uske saath hi chhup jata hai
              document.querySelector<HTMLDialogElement>('dialog[open]')?.close();
              alerts.error('noAccess');
            });
        }
      },
    })
  );
};
