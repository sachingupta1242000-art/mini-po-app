import { HttpClient, HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { firstValueFrom, retry, tap } from 'rxjs';
import { TextKey } from '../i18n/texts';
import { Notifications } from '../notifications';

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
}

interface AuthStatus {
  setupNeeded: boolean;
  user: SessionUser | null;
}

@Injectable({ providedIn: 'root' })
export class Auth {
  private readonly http = inject(HttpClient);
  private readonly notifications = inject(Notifications);

  readonly user = signal<SessionUser | null>(null);
  readonly setupNeeded = signal(false);
  readonly serverDown = signal(false);
  readonly ready = signal(false);

  // Login ke baad pehla page
  homeUrl() {
    return this.user()?.role === 'SuperAdmin' ? '/companies' : '/suppliers';
  }

  // App khulte hi server se poochta hai ki kaun login hai.
  // API start ho rahi ho to 20 second tak dobara try karta hai.
  async load() {
    try {
      const status = await firstValueFrom(
        this.http.get<AuthStatus>('/api/auth/status').pipe(retry({ count: 10, delay: 2000 }))
      );
      this.user.set(status.user);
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
        // Pichhle user ki notifications naye user ko na dikhein
        this.notifications.clear();
        this.user.set(u);
      })
    );
  }

  setup(fullName: string, username: string, password: string) {
    return this.http.post<SessionUser>('/api/auth/setup', { fullName, username, password }).pipe(
      tap((u) => {
        this.user.set(u);
        this.setupNeeded.set(false);
      })
    );
  }

  logout() {
    return this.http.post<void>('/api/auth/logout', {}).pipe(
      tap(() => {
        this.user.set(null);
        this.notifications.clear();
      })
    );
  }
}

// Login na ho to login page. Role na mile to us user ke home page par.
// Asli suraksha API par hai, ye sirf page chhupata hai.
export const allow = (...roles: Role[]): CanActivateFn => async () => {
  const auth = inject(Auth);
  const router = inject(Router);
  if (!auth.ready()) await auth.load();
  const user = auth.user();
  if (!user) return router.createUrlTree(['/login']);
  return roles.includes(user.role) ? true : router.createUrlTree([auth.homeUrl()]);
};

// Login page: pehle se login ho to seedha home page par
export const guestGuard: CanActivateFn = async () => {
  const auth = inject(Auth);
  const router = inject(Router);
  if (!auth.ready()) await auth.load();
  return auth.user() ? router.createUrlTree([auth.homeUrl()]) : true;
};

// Login ka time khatam ho jaye (401) to login page par le jata hai
export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(Auth);
  const router = inject(Router);
  return next(request).pipe(
    tap({
      error: (e: HttpErrorResponse) => {
        if (e.status === 401 && !request.url.startsWith('/api/auth/')) {
          auth.user.set(null);
          router.navigate(['/login']);
        }
      },
    })
  );
};
