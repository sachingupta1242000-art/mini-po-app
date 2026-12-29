import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Alerts } from '../../alerts';
import { Auth } from '../../auth/auth';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { Order, orderName, statusTexts } from '../purchase-order';
import { PurchaseOrderService } from '../purchase-order-service';

// Ek PO poora: details, approvals, aur us user ke buttons jo wo abhi kar sakta hai
@Component({
  selector: 'app-order-view',
  standalone: false,
  styleUrl: './order-view.css',
  templateUrl: './order-view.html',
})
export class OrderView implements OnInit {
  private readonly service = inject(PurchaseOrderService);
  private readonly router = inject(Router);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  readonly auth = inject(Auth);

  private readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly orderName = orderName;
  readonly statusTexts = statusTexts;

  readonly order = signal<Order | null>(null);
  readonly busy = signal(false);
  readonly error = signal<TextKey | ''>('');

  ngOnInit() {
    this.load();
  }

  private load() {
    this.service.getById(this.id).subscribe({
      next: (order) => {
        this.order.set(order);
        this.busy.set(false);
      },
      error: () => this.error.set('ordersError'),
    });
  }

  submit() {
    this.run(this.service.submit(this.id), 'orderSubmitted');
  }

  withdraw() {
    this.run(this.service.withdraw(this.id), 'orderWithdrawn');
  }

  approve() {
    this.run(this.service.approve(this.id), 'orderApproved');
  }

  async reject() {
    const reason = await this.alerts.askText('rejectTitle', 'rejectHint', 'requiredError', 200, 'reject');
    if (reason) this.run(this.service.reject(this.id, reason), 'orderRejected');
  }

  async remove(order: Order) {
    const name = orderName(order.number);
    if (!(await this.alerts.confirmDelete(name))) return;

    this.service.delete(this.id).subscribe({
      next: () => {
        this.alerts.success('orderDeleted', name);
        this.router.navigate(['/purchase-orders']);
      },
      error: () => this.alerts.error('deleteError', name),
    });
  }

  print() {
    window.print();
  }

  private run(request: Observable<void>, message: TextKey) {
    const name = orderName(this.order()!.number);
    this.busy.set(true);

    request.subscribe({
      next: () => {
        this.alerts.success(message, name);
        this.notifications.add(message, name);
        this.load();
        this.auth.load(); // Menu ka "waiting for me" number taaza karne ke liye
      },
      error: (e: HttpErrorResponse) => {
        const reason = e.error?.title;
        if (reason === 'noApprovers' || reason === 'inactiveApprover') this.alerts.error(reason);
        else this.alerts.error(e.status === 409 ? 'orderChanged' : 'orderSaveError');
        this.load();
      },
    });
  }
}
