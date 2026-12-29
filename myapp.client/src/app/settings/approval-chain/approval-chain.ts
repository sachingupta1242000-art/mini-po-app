import { HttpClient } from '@angular/common/http';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { User } from '../../users/user-service';

interface Approver {
  userId: number;
  fullName: string;
  isActive: boolean;
}

const MAX_APPROVERS = 10;

// Settings page ka hissa: Admin approvers aur unka order tay karta hai. Har badlav turant save hota hai.
@Component({
  selector: 'app-approval-chain',
  standalone: false,
  styleUrl: './approval-chain.css',
  templateUrl: './approval-chain.html',
})
export class ApprovalChain implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly alerts = inject(Alerts);
  private readonly url = '/api/approval-chain';

  readonly users = input.required<User[]>();

  readonly chain = signal<Approver[]>([]);
  readonly busy = signal(true);
  readonly error = signal<TextKey | ''>('');

  // Active users jo chain mein nahi hain
  readonly available = computed(() =>
    this.chain().length >= MAX_APPROVERS
      ? []
      : this.users().filter((u) => u.isActive && !this.chain().some((a) => a.userId === u.id))
  );

  ngOnInit() {
    this.http.get<Approver[]>(this.url).subscribe({
      next: (chain) => {
        this.chain.set(chain);
        this.busy.set(false);
      },
      error: () => this.error.set('usersError'),
    });
  }

  add(userId: number) {
    const user = this.available().find((u) => u.id === userId);
    if (user) this.save([...this.chain(), { userId, fullName: user.fullName, isActive: true }]);
  }

  remove(index: number) {
    this.save(this.chain().filter((_, i) => i !== index));
  }

  // by: -1 upar, +1 neeche
  move(index: number, by: number) {
    const chain = [...this.chain()];
    const [approver] = chain.splice(index, 1);
    chain.splice(index + by, 0, approver);
    this.save(chain);
  }

  private save(chain: Approver[]) {
    this.busy.set(true);
    this.http.put<void>(this.url, { userIds: chain.map((a) => a.userId) }).subscribe({
      next: () => {
        this.chain.set(chain);
        this.busy.set(false);
        this.alerts.success('chainSaved');
      },
      error: () => {
        this.busy.set(false);
        this.alerts.error('chainError');
      },
    });
  }
}
