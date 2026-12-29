import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { Item } from '../item';
import { ItemService } from '../item-service';

@Component({
  selector: 'app-item-list',
  standalone: false,
  // Table ka design supplier list wala hi hai
  styleUrl: '../../suppliers/supplier-list/supplier-list.css',
  templateUrl: './item-list.html',
})
export class ItemList implements OnInit {
  private readonly service = inject(ItemService);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);

  readonly items = signal<Item[]>([]);
  readonly loading = signal(false);
  readonly error = signal<TextKey | ''>('');

  ngOnInit() {
    this.load();
  }

  load(search = '') {
    this.loading.set(true);
    this.error.set('');

    this.service.getAll(search).subscribe({
      next: (result) => {
        this.items.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('itemsError');
        this.loading.set(false);
      },
    });
  }

  async remove(item: Item) {
    if (!(await this.alerts.confirmDelete(item.name))) return;

    this.service.delete(item.id).subscribe({
      next: () => {
        this.items.update((list) => list.filter((s) => s.id !== item.id));
        this.alerts.success('itemDeleted', item.name);
        this.notifications.add('itemDeleted', item.name);
      },
      error: (e: HttpErrorResponse) => this.alerts.error(e.status === 409 ? 'inUseError' : 'deleteError', item.name),
    });
  }
}
