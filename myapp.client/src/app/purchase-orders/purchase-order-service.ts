import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Order, OrderOptions, OrderRow, SaveOrder, SavedOrder } from './purchase-order';

@Injectable({ providedIn: 'root' })
export class PurchaseOrderService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/purchase-orders';

  // filter: '' = saare, 'mine' = mere approval ke liye, warna status
  getAll(search: string, filter: string) {
    const params: Record<string, string> = { search };
    if (filter === 'mine') params['waitingForMe'] = 'true';
    else if (filter) params['status'] = filter;
    return this.http.get<OrderRow[]>(this.url, { params });
  }

  getById(id: number) {
    return this.http.get<Order>(`${this.url}/${id}`);
  }

  getOptions(orderId: number) {
    const params: Record<string, number> = orderId ? { orderId } : {};
    return this.http.get<OrderOptions>(`${this.url}/options`, { params });
  }

  create(order: SaveOrder) {
    return this.http.post<SavedOrder>(this.url, order);
  }

  update(id: number, order: SaveOrder) {
    return this.http.put<SavedOrder>(`${this.url}/${id}`, order);
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  submit(id: number) {
    return this.http.post<void>(`${this.url}/${id}/submit`, {});
  }

  withdraw(id: number) {
    return this.http.post<void>(`${this.url}/${id}/withdraw`, {});
  }

  approve(id: number) {
    return this.http.post<void>(`${this.url}/${id}/approve`, {});
  }

  reject(id: number, reason: string) {
    return this.http.post<void>(`${this.url}/${id}/reject`, { reason });
  }
}
