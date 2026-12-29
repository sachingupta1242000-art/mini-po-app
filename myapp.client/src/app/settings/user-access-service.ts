import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { DataAccess } from '../auth/auth';

// User ko kya dikhega, aur bell milegi ya nahi
export interface UserAccess {
  supplierAccess: DataAccess;
  canUseItems: boolean;
  purchaseOrderAccess: DataAccess;
  receivesNotifications: boolean;
}

// User ko Settings ke kaun se tabs milenge
export interface SettingsAccess {
  canManageApprovals: boolean;
  canManageSeries: boolean;
  canManageNotifications: boolean;
}

export interface UserAccessRow extends UserAccess, SettingsAccess {
  id: number;
  fullName: string;
  role: 'Admin' | 'User';
}

@Injectable({ providedIn: 'root' })
export class UserAccessService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/user-access';

  getAll() {
    return this.http.get<UserAccessRow[]>(this.url);
  }

  update(id: number, access: UserAccess) {
    return this.http.put<void>(`${this.url}/${id}`, access);
  }

  updateSettings(id: number, access: SettingsAccess) {
    return this.http.put<void>(`${this.url}/${id}/settings`, access);
  }
}
