import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable, forkJoin, of } from 'rxjs';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { SaveItem } from '../item';
import { ItemService } from '../item-service';

// Add aur Edit dono isi form se hote hain. URL mein id ho to Edit.
@Component({
  selector: 'app-item-form',
  standalone: false,
  // Form ka design supplier form wala hi hai
  styleUrls: ['../../suppliers/supplier-form/supplier-form.css', './item-form.css'],
  templateUrl: './item-form.html',
})
export class ItemForm implements OnInit {
  private readonly service = inject(ItemService);
  private readonly router = inject(Router);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly units = signal<string[]>([]);
  readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly ready = signal(false);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');

  private readonly filled = [Validators.required, Validators.pattern(/\S/)];

  // Zaroori number, 0 se max tak, decimal ke baad 2 ank tak
  private amount(max: number) {
    return [Validators.required, Validators.min(0), Validators.max(max), Validators.pattern(/^\d+(\.\d{1,2})?$/)];
  }

  readonly form = this.fb.group({
    code: ['', this.filled],
    name: ['', this.filled],
    unit: ['Nos'],
    rate: [null as number | null, this.amount(99999999.99)],
    gstPercent: [18 as number | null, this.amount(100)],
    isActive: [true],
  });

  ngOnInit() {
    // Units aur (Edit mein) item, dono aane ke baad form dikhta hai
    forkJoin({
      units: this.service.getUnits(),
      item: this.id ? this.service.getById(this.id) : of(null),
    }).subscribe({
      next: ({ units, item }) => {
        this.units.set(units);
        if (item) {
          const { id, ...values } = item;
          this.form.setValue(values);
        }
        this.ready.set(true);
      },
      error: () => this.error.set('itemsError'),
    });
  }

  invalid(name: keyof typeof this.form.controls) {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  async addUnit() {
    const name = await this.alerts.askText('addUnit', 'unitHint', 'unitError', 10);
    if (!name) return;

    this.service.addUnit(name).subscribe({
      next: (unit) => {
        // Unit pehle se ho to dobara list mein nahi jodte, bas chun lete hain
        if (!this.units().includes(unit.name)) this.units.update((list) => [...list, unit.name]);
        this.form.controls.unit.setValue(unit.name);
        this.alerts.success('unitAdded', unit.name);
      },
      error: () => this.alerts.error('unitSaveError'),
    });
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    // Upar validation ho chuka hai, isliye rate aur gstPercent yahan khaali nahi ho sakte
    const item = this.form.getRawValue() as SaveItem;
    const request: Observable<unknown> = this.id
      ? this.service.update(this.id, item)
      : this.service.create(item);

    this.saving.set(true);
    request.subscribe({
      next: () => {
        const message = this.id ? 'itemUpdated' : 'itemAdded';
        this.alerts.success(message, item.name);
        this.notifications.add(message, item.name);
        this.router.navigate(['/items']);
      },
      error: (e: HttpErrorResponse) => {
        this.alerts.error(e.status === 409 ? 'duplicateItem' : 'itemSaveError');
        this.saving.set(false);
      },
    });
  }
}
