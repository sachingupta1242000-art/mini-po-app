import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { Subscription } from 'rxjs';
import { AppNotification } from './notification';

// Bell ki notifications. Server par save hoti hain, isliye har device par wahi dikhti hain.
@Injectable({ providedIn: 'root' })
export class Notifications {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/notifications';
  private request?: Subscription;

  readonly items = signal<AppNotification[]>([]);
  readonly unread = signal(0);

  // Load na ho to purani list rehti hai, agli baar phir koshish hogi
  load(markRead = false) {
    this.request?.unsubscribe();
    this.request = this.http.get<{ unread: number; items: AppNotification[] }>(this.url).subscribe({
      next: ({ unread, items }) => {
        this.items.set(items);
        this.unread.set(unread);
        if (markRead && unread) this.markRead(items[0].id);
      },
      error: () => {},
    });
  }

  clear() {
    const newest = this.items()[0];
    if (!newest) return;

    this.http.delete<void>(this.url, { params: { upTo: newest.id } }).subscribe({
      next: () => this.load(),
      error: () => {},
    });
  }

  // Login ya logout par, taaki pichhle user ki notifications na dikhein
  reset() {
    this.request?.unsubscribe();
    this.items.set([]);
    this.unread.set(0);
  }

  private markRead(upTo: number) {
    this.http.post<void>(`${this.url}/read`, null, { params: { upTo } }).subscribe({
      next: () => this.unread.set(0),
      error: () => {},
    });
  }
}
