import { Component, OnInit, inject, signal } from '@angular/core';
import { TextKey } from '../../i18n/texts';
import { User, UserService } from '../user-service';

@Component({
  selector: 'app-user-list',
  standalone: false,
  // Table ka design supplier list wala hi hai
  styleUrl: '../../suppliers/supplier-list/supplier-list.css',
  templateUrl: './user-list.html',
})
export class UserList implements OnInit {
  private readonly service = inject(UserService);

  readonly users = signal<User[]>([]);
  readonly loading = signal(true);
  readonly error = signal<TextKey | ''>('');

  ngOnInit() {
    this.service.getAll().subscribe({
      next: (result) => {
        this.users.set(result);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('usersError');
        this.loading.set(false);
      },
    });
  }
}
