import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { concatMap, of } from 'rxjs';
import { Alerts } from '../../alerts';
import { Auth, can } from '../../auth/auth';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { OrderRow, statusTexts } from '../purchase-order';
import { PurchaseOrderService } from '../purchase-order-service';

@Component({
  selector: 'app-order-list',
  standalone: false,
  styleUrls: ['../../suppliers/supplier-list/supplier-list.css', './order-list.css'],
  templateUrl: './order-list.html',
})
export class OrderList implements OnInit {
  private readonly service = inject(PurchaseOrderService);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  private readonly router = inject(Router);
  private readonly auth = inject(Auth);
  private readonly user = this.auth.user();

  // Pichhli search, taaki list ko waisa hi dobara load kar sakein
  private lastSearch = '';
  private lastFilter = '';

  readonly canCreate = !!this.user && can.createOrders(this.user);
  readonly statusTexts = statusTexts;
  readonly filters: { value: string; text: TextKey }[] = [
    { value: '', text: 'allOrders' },
    { value: 'mine', text: 'waitingForMe' },
    { value: 'Draft', text: 'statusDraft' },
    { value: 'Submitted', text: 'statusSubmitted' },
    { value: 'Approved', text: 'statusApproved' },
    { value: 'Rejected', text: 'statusRejected' },
  ];

  readonly orders = signal<OrderRow[]>([]);
  readonly loading = signal(false);
  readonly error = signal<TextKey | ''>('');

  ngOnInit() {
    this.load('', '');
  }

  load(search: string, filter: string) {
    this.lastSearch = search;
    this.lastFilter = filter;
    this.loading.set(true);
    this.error.set('');

    this.service.getAll(search, filter).subscribe({
      next: (result) => {
        this.orders.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('ordersError');
        this.loading.set(false);
      },
    });
  }

  // Draft ya Rejected seedha khulta hai. In approval ho to pehle wapas lete hain.
  async edit(order: OrderRow) {
    const editPage = ['/purchase-orders', order.id, 'edit'];
    if (order.canEdit) {
      this.router.navigate(editPage);
      return;
    }

    if (!(await this.alerts.confirmWithdraw(order.code, 'edit'))) return;

    this.service.withdraw(order.id).subscribe({
      next: () => {
        this.auth.load(); // Menu ka "waiting for me" number taaza karne ke liye
        this.router.navigate(editPage);
      },
      error: (e: HttpErrorResponse) => this.failed(e, order),
    });
  }

  async remove(order: OrderRow) {
    const sure = order.canEdit
      ? await this.alerts.confirmDelete(order.code)
      : await this.alerts.confirmWithdraw(order.code, 'delete');
    if (!sure) return;

    const ready = order.canEdit ? of(undefined) : this.service.withdraw(order.id);
    ready.pipe(concatMap(() => this.service.delete(order.id))).subscribe({
      next: () => {
        this.orders.update((list) => list.filter((o) => o.id !== order.id));
        this.alerts.success('orderDeleted', order.code);
        this.notifications.add('orderDeleted', order.code);
        this.auth.load();
      },
      error: (e: HttpErrorResponse) => this.failed(e, order),
    });
  }

  // 409: is beech kisi ne approve ya reject kar diya, isliye list taaza karte hain
  private failed(e: HttpErrorResponse, order: OrderRow) {
    if (e.status === 409) this.alerts.error('orderChanged');
    else this.alerts.error('orderSaveError', order.code);
    this.load(this.lastSearch, this.lastFilter);
  }
}
