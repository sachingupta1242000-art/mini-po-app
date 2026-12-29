import { Component, inject } from '@angular/core';
import { Auth, can } from './auth/auth';

@Component({
  selector: 'app-root',
  standalone: false,
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  readonly auth = inject(Auth);
  readonly can = can;
}
