import { Component, OnInit, inject, signal } from '@angular/core';
import { Auth, can } from '../../auth/auth';
import { TextKey } from '../../i18n/texts';
import { OrderRow, orderName, statusTexts } from '../purchase-order';
import { PurchaseOrderService } from '../purchase-order-service';

@Component({
  selector: 'app-order-list',
  standalone: false,
  styleUrls: ['../../suppliers/supplier-list/supplier-list.css', './order-list.css'],
  templateUrl: './order-list.html',
})
export class OrderList implements OnInit {
  private readonly service = inject(PurchaseOrderService);
  private readonly user = inject(Auth).user();

  readonly canCreate = !!this.user && can.createOrders(this.user);
  readonly orderName = orderName;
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
}
