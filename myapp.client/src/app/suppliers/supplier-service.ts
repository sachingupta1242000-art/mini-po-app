import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { retry } from 'rxjs';
import { SaveSupplier, Supplier } from './supplier';

// Supplier API ki saari calls yahin se hoti hain
@Injectable({ providedIn: 'root' })
export class SupplierService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/suppliers';

  getAll(search: string) {
    // API start ho rahi ho to 3 baar dobara try karta hai
    return this.http
      .get<Supplier[]>(this.url, { params: { search } })
      .pipe(retry({ count: 3, delay: 2000 }));
  }

  getById(id: number) {
    return this.http.get<Supplier>(`${this.url}/${id}`);
  }

  create(supplier: SaveSupplier) {
    return this.http.post<void>(this.url, supplier);
  }

  update(id: number, supplier: SaveSupplier) {
    return this.http.put<void>(`${this.url}/${id}`, supplier);
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
