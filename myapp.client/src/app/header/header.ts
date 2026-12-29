import { Component, ElementRef, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Alerts } from '../alerts';
import { Auth, can, roleTexts } from '../auth/auth';
import { Translator } from '../i18n/translator';
import { AppNotification, events, fillTemplate } from '../notification';
import { Notifications } from '../notifications';
import { statusTexts } from '../purchase-orders/purchase-order';

const REFRESH_MS = 30_000;

@Component({
  selector: 'app-header',
  standalone: false,
  styleUrl: './header.css',
  templateUrl: './header.html',
  host: {
    '(document:click)': 'closeIfOutside($event)',
    '(document:visibilitychange)': 'refresh()',
    '(document:keydown.escape)': 'openMenu.set(null)',
  },
})
export class Header implements OnInit, OnDestroy {
  readonly auth = inject(Auth);
  readonly can = can;
  readonly roleTexts = roleTexts;
  readonly statusTexts = statusTexts;
  readonly notifications = inject(Notifications);
  private readonly translator = inject(Translator);
  private readonly alerts = inject(Alerts);
  private readonly router = inject(Router);
  private readonly element = inject<ElementRef<HTMLElement>>(ElementRef);

  // Ek time par ek hi menu khulta hai
  readonly openMenu = signal<'bell' | 'user' | null>(null);

  private timer?: ReturnType<typeof setInterval>;

  ngOnInit() {
    this.refresh();
    this.timer = setInterval(() => this.refresh(), REFRESH_MS);
  }

  ngOnDestroy() {
    clearInterval(this.timer);
  }

  // Tab saamne na ho to server ko baar baar nahi poochte. Wapas aate hi taaza hota hai.
  refresh() {
    const user = this.auth.user();
    if (user && can.notifications(user) && !document.hidden) this.notifications.load();
  }

  // Company ka apna message ho to wo, warna default message is user ki bhasha mein
  message({ event, message, reason, actorName, order }: AppNotification) {
    if (message) return message;

    const standard = events.find((e) => e.id === event)!.message;
    return fillTemplate(this.translator.text(standard), {
      poNumber: order.code,
      user: actorName,
      createdBy: order.createdBy,
      supplier: order.supplierName,
      reason: reason ?? '',
    });
  }

  toggle(menu: 'bell' | 'user') {
    this.openMenu.update((open) => (open === menu ? null : menu));
    if (this.openMenu() === 'bell') this.notifications.load(true);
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
