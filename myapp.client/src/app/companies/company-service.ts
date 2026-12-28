import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface Company {
  id: number;
  name: string;
  gstNumber: string | null;
  phone: string | null;
  isActive: boolean;
  userCount: number;
  logoUrl: string | null;
}

export interface UpdateCompany extends Omit<Company, 'id' | 'userCount' | 'logoUrl'> {
  // PNG, base64 mein. Null = logo mein koi badlav nahi.
  newLogo: string | null;
  removeLogo: boolean;
}

export interface CreateCompany extends UpdateCompany {
  admin: { fullName: string; username: string; password: string };
}

@Injectable({ providedIn: 'root' })
export class CompanyService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/companies';

  getAll() {
    return this.http.get<Company[]>(this.url);
  }

  getById(id: number) {
    return this.http.get<Company>(`${this.url}/${id}`);
  }

  create(company: CreateCompany) {
    return this.http.post<void>(this.url, company);
  }

  update(id: number, company: UpdateCompany) {
    return this.http.put<void>(`${this.url}/${id}`, company);
  }
}
