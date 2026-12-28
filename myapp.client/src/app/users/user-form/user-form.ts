import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { Observable } from 'rxjs';
import { Alerts } from '../../alerts';
import { Auth } from '../../auth/auth';
import { TextKey } from '../../i18n/texts';
import { Notifications } from '../../notifications';
import { User, UserService } from '../user-service';

// Admin yahan naya user banata hai, ya role, status aur password badalta hai
@Component({
  selector: 'app-user-form',
  standalone: false,
  styleUrl: '../../suppliers/supplier-form/supplier-form.css',
  templateUrl: './user-form.html',
})
export class UserForm implements OnInit {
  private readonly service = inject(UserService);
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  private readonly alerts = inject(Alerts);
  private readonly notifications = inject(Notifications);
  private readonly fb = inject(NonNullableFormBuilder);

  readonly id = Number(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly ownAccount = this.id === this.auth.user()?.id;
  readonly ready = signal(!this.id);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');

  readonly form = this.fb.group({
    fullName: ['', [Validators.required, Validators.pattern(/\S/)]],
    username: ['', [Validators.required, Validators.pattern(/\S/)]],
    // Edit mein password khaali chhod sakte hain
    password: ['', this.id ? Validators.minLength(8) : [Validators.required, Validators.minLength(8)]],
    role: ['User' as User['role']],
    isActive: [true],
  });

  ngOnInit() {
    if (!this.id) return;

    this.form.controls.username.disable();
    if (this.ownAccount) {
      this.form.controls.role.disable();
      this.form.controls.isActive.disable();
    }

    this.service.getById(this.id).subscribe({
      next: ({ fullName, username, role, isActive }) => {
        this.form.patchValue({ fullName, username, role, isActive });
        this.ready.set(true);
      },
      error: () => this.error.set('usersError'),
    });
  }

  invalid(name: keyof typeof this.form.controls) {
    const control = this.form.controls[name];
    return control.invalid && control.touched;
  }

  save() {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { fullName, username, password, role, isActive } = this.form.getRawValue();
    const request: Observable<unknown> = this.id
      ? this.service.update(this.id, { fullName, role, isActive, newPassword: password || null })
      : this.service.create({ fullName, username, password, role });

    this.saving.set(true);
    request.subscribe({
      next: () => {
        const message = this.id ? 'userUpdated' : 'userAdded';
        this.alerts.success(message, fullName);
        this.notifications.add(message, fullName);
        // Apna naam badla ho to header mein bhi badle
        if (this.ownAccount) this.auth.load();
        this.router.navigate(['/users']);
      },
      error: (e: HttpErrorResponse) => {
        this.alerts.error(e.status === 409 ? 'duplicateUser' : 'userSaveError');
        this.saving.set(false);
      },
    });
  }
}
