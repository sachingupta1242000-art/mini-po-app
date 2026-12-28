import { Injectable, computed, signal } from '@angular/core';
import { TextKey } from './i18n/texts';

export interface AppNotification {
  id: number;
  key: TextKey;
  name: string;
  time: number;
  read: boolean;
}

const STORAGE_KEY = 'notifications';
const MAX_ITEMS = 20;

// Bell ki notifications. Abhi isi browser mein save hoti hain, database mein nahi.
@Injectable({ providedIn: 'root' })
export class Notifications {
  readonly items = signal<AppNotification[]>(this.readSaved());
  readonly unread = computed(() => this.items().filter((n) => !n.read).length);

  add(key: TextKey, name: string) {
    const time = Date.now();
    const id = (this.items()[0]?.id ?? 0) + 1;
    this.save([{ id, key, name, time, read: false }, ...this.items()].slice(0, MAX_ITEMS));
  }

  markAllRead() {
    this.save(this.items().map((n) => ({ ...n, read: true })));
  }

  clear() {
    this.save([]);
  }

  private save(items: AppNotification[]) {
    this.items.set(items);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(items));
  }

  private readSaved(): AppNotification[] {
    try {
      return JSON.parse(localStorage.getItem(STORAGE_KEY) ?? '[]');
    } catch {
      return [];
    }
  }
}
