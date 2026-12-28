import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TextKey } from '../../i18n/texts';
import { Auth } from '../auth';

// Login page. Database mein koi user na ho to yahi page pehla Admin user banata hai.
@Component({
  selector: 'app-login',
  standalone: false,
  styleUrl: './login.css',
  templateUrl: './login.html',
})
export class Login {
  readonly auth = inject(Auth);
  private readonly router = inject(Router);

  readonly busy = signal(false);
  readonly showPassword = signal(false);
  readonly error = signal<TextKey | ''>('');

  readonly form = inject(NonNullableFormBuilder).group({
    fullName: '',
    username: ['', [Validators.required, Validators.pattern(/\S/)]],
    password: ['', Validators.required],
  });

  async tryAgain() {
    this.busy.set(true);
    await this.auth.load();
    this.busy.set(false);
    if (this.auth.user()) this.router.navigate([this.auth.homeUrl()]);
  }

  submit() {
    const { fullName, username, password } = this.form.getRawValue();
    const setup = this.auth.setupNeeded();

    if (this.form.invalid || (setup && (!fullName.trim() || password.length < 8))) {
      this.error.set('fillAll');
      return;
    }

    this.busy.set(true);
    this.error.set('');
    const request = setup ? this.auth.setup(fullName, username, password) : this.auth.login(username, password);

    request.subscribe({
      next: () => this.router.navigate([this.auth.homeUrl()]),
      error: (e: HttpErrorResponse) => {
        const messages: Record<number, TextKey> = { 401: 'loginError', 403: 'inactiveError', 409: 'duplicateUser' };
        this.error.set(messages[e.status] ?? 'serverError');
        this.busy.set(false);
      },
    });
  }
}
