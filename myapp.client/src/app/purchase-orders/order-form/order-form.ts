import { formatDate } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { forkJoin, of } from 'rxjs';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { ItemOption, OrderOptions, SaveOrder, orderName } from '../purchase-order';
import { PurchaseOrderService } from '../purchase-order-service';

// Server bhi aise hi round karta hai. Yahan ka total sirf dikhane ke liye hai, asli server banata hai.
const round = (value: number) => Math.round((value + Number.EPSILON) * 100) / 100;

@Component({
  selector: 'app-order-form',
  standalone: false,
  styleUrls: ['../../suppliers/supplier-form/supplier-form.css', './order-form.css'],
  templateUrl: './order-form.html',
})
export class OrderForm implements OnInit {
  private readonly service = inject(PurchaseOrderService);
  private readonly router = inject(Router);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly options = signal<OrderOptions>({ suppliers: [], items: [] });
  readonly ready = signal(false);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');

  readonly form = this.fb.group({
    supplierId: [0, Validators.min(1)],
    date: [formatDate(new Date(), 'yyyy-MM-dd', 'en-US'), Validators.required],
    notes: ['', Validators.maxLength(500)],
    lines: this.fb.array([this.newLine()]),
  });

  get lines() {
    return this.form.controls.lines;
  }

  ngOnInit() {
    forkJoin({
      options: this.service.getOptions(this.id),
      order: this.id ? this.service.getById(this.id) : of(null),
    }).subscribe({
      next: ({ options, order }) => {
        if (order && !order.canEdit) {
          this.error.set('orderChanged');
          return;
        }
        this.options.set(options);
        if (order) {
          this.form.patchValue({ supplierId: order.supplier.id, date: order.date, notes: order.notes ?? '' });
          this.lines.clear();
          order.lines.forEach((l) => this.lines.push(this.newLine(l.itemId, l.quantity, l.rate)));
        }
        this.ready.set(true);
      },
      error: () => this.error.set('ordersError'),
    });
  }

  private newLine(itemId = 0, quantity: number | null = 1, rate: number | null = null) {
    return this.fb.group({
      itemId: [itemId, Validators.min(1)],
      quantity: [
        quantity,
        [Validators.required, Validators.min(0.001), Validators.max(999999.999), Validators.pattern(/^\d+(\.\d{1,3})?$/)],
      ],
      rate: [
        rate,
        [Validators.required, Validators.min(0), Validators.max(99999999.99), Validators.pattern(/^\d+(\.\d{1,2})?$/)],
      ],
    });
  }

  addLine() {
    this.lines.push(this.newLine());
  }

  removeLine(index: number) {
    this.lines.removeAt(index);
  }

  item(index: number): ItemOption | undefined {
    const id = this.lines.at(index).controls.itemId.value;
    return this.options().items.find((i) => i.id === id);
  }

  // Item chunte hi master wala rate bhar jata hai, user use badal sakta hai
  fillRate(index: number) {
    this.lines.at(index).controls.rate.setValue(this.item(index)?.rate ?? null);
  }

  amount(index: number) {
    const { quantity, rate } = this.lines.at(index).getRawValue();
    return round((quantity ?? 0) * (rate ?? 0));
  }

  totals() {
    let subTotal = 0;
    let gst = 0;
    this.lines.controls.forEach((_, i) => {
      const amount = this.amount(i);
      subTotal += amount;
      gst += round((amount * (this.item(i)?.gstPercent ?? 0)) / 100);
    });
    return { subTotal, gst, total: subTotal + gst };
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    const order: SaveOrder = {
      supplierId: value.supplierId,
      date: value.date,
      notes: value.notes.trim() || null,
      // Upar validation ho chuka hai, isliye quantity aur rate khaali nahi ho sakte
      lines: value.lines.map((l) => ({ itemId: l.itemId, quantity: l.quantity!, rate: l.rate! })),
    };

    this.saving.set(true);
    const request = this.id ? this.service.update(this.id, order) : this.service.create(order);
    request.subscribe({
      next: (saved) => {
        const name = orderName(saved.number);
        this.alerts.success('orderSaved', name);
        this.notifications.add('orderSaved', name);
        this.router.navigate(['/purchase-orders', saved.id]);
      },
      error: (e: HttpErrorResponse) => {
        this.saving.set(false);
        if (e.status === 409) {
          // Is beech PO approval mein chala gaya
          this.alerts.error('orderChanged');
          this.router.navigate(['/purchase-orders', this.id]);
          return;
        }
        this.alerts.error('orderSaveError');
      },
    });
  }
}
