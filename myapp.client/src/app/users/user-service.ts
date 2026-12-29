import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { DataAccess } from '../auth/auth';

// Company Admin sirf Admin aur User bana sakta hai
export interface User {
  id: number;
  username: string;
  fullName: string;
  role: 'Admin' | 'User';
  isActive: boolean;
  supplierAccess: DataAccess;
  canUseItems: boolean;
  purchaseOrderAccess: DataAccess;
}

export type UserAccess = Pick<User, 'supplierAccess' | 'canUseItems' | 'purchaseOrderAccess'>;

export interface CreateUser {
  fullName: string;
  username: string;
  password: string;
  role: User['role'];
}

export interface UpdateUser {
  fullName: string;
  role: User['role'];
  isActive: boolean;
  newPassword: string | null;
}

@Injectable({ providedIn: 'root' })
export class UserService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/users';

  getAll() {
    return this.http.get<User[]>(this.url);
  }

  getById(id: number) {
    return this.http.get<User>(`${this.url}/${id}`);
  }

  create(user: CreateUser) {
    return this.http.post<User>(this.url, user);
  }

  update(id: number, user: UpdateUser) {
    return this.http.put<void>(`${this.url}/${id}`, user);
  }

  updateAccess(id: number, access: UserAccess) {
    return this.http.put<void>(`${this.url}/${id}/access`, access);
  }
}
