import { Component, ElementRef, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Alerts } from '../alerts';
import { Auth, roleTexts } from '../auth/auth';
import { Notifications } from '../notifications';

@Component({
  selector: 'app-header',
  standalone: false,
  styleUrl: './header.css',
  templateUrl: './header.html',
  host: {
    '(document:click)': 'closeIfOutside($event)',
    '(document:keydown.escape)': 'openMenu.set(null)',
  },
})
export class Header {
  readonly auth = inject(Auth);
  readonly roleTexts = roleTexts;
  readonly notifications = inject(Notifications);
  private readonly alerts = inject(Alerts);
  private readonly router = inject(Router);
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);

  // Ek time par ek hi menu khulta hai
  readonly openMenu = signal<'bell' | 'user' | null>(null);

  toggle(menu: 'bell' | 'user') {
    this.openMenu.update((open) => (open === menu ? null : menu));
    if (this.openMenu() === 'bell') this.notifications.markAllRead();
  }

  closeIfOutside(event: Event) {
    if (!event.composedPath().includes(this.element.nativeElement)) this.openMenu.set(null);
  }

  logout() {
    this.auth.logout().subscribe({
      next: () => this.router.navigate(['/login']),
      error: () => this.alerts.error('serverError'),
    });
  }
}
