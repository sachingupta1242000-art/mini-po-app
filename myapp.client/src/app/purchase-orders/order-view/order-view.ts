import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Alerts } from '../../alerts';
import { Auth } from '../../auth/auth';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { Order, statusTexts } from '../purchase-order';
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

  private readonly route = inject(ActivatedRoute);
  private id = 0;
  readonly statusTexts = statusTexts;

  readonly order = signal<Order | null>(null);
  readonly busy = signal(false);
  readonly error = signal<TextKey | ''>('');

  ngOnInit() {
    // Bell se ek PO se doosre par jaane par page wahi rehta hai, sirf id badalti hai
    this.route.paramMap.subscribe((params) => {
      this.id = Number(params.get('id'));
      this.order.set(null);
      this.error.set('');
      this.load();
    });
  }

  private load() {
    this.service.getById(this.id).subscribe({
      next: (order) => {
        if (order.id !== this.id) return; // Tab tak doosra PO khul gaya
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
    if (!(await this.alerts.confirmDelete(order.code))) return;

    this.service.delete(this.id).subscribe({
      next: () => {
        this.alerts.success('orderDeleted', order.code);
        this.router.navigate(['/purchase-orders']);
      },
      error: () => this.alerts.error('deleteError', order.code),
    });
  }

  print() {
    window.print();
  }

  private run(request: Observable<void>, message: TextKey) {
    const name = this.order()!.code;
    this.busy.set(true);

    request.subscribe({
      next: () => {
        this.alerts.success(message, name);
        this.notifications.load();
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
