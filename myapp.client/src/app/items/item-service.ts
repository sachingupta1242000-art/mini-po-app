import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { retry } from 'rxjs';
import { Item, SaveItem } from './item';

// Item API ki saari calls yahin se hoti hain
@Injectable({ providedIn: 'root' })
export class ItemService {
  private readonly http = inject(HttpClient);
  private readonly url = '/api/items';

  getAll(search: string) {
    // API start ho rahi ho to 3 baar dobara try karta hai
    return this.http
      .get<Item[]>(this.url, { params: { search } })
      .pipe(retry({ count: 3, delay: 2000 }));
  }

  getById(id: number) {
    return this.http.get<Item>(`${this.url}/${id}`);
  }

  create(item: SaveItem) {
    return this.http.post<void>(this.url, item);
  }

  update(id: number, item: SaveItem) {
    return this.http.put<void>(`${this.url}/${id}`, item);
  }

  delete(id: number) {
    return this.http.delete<void>(`${this.url}/${id}`);
  }

  getUnits() {
    return this.http.get<string[]>('/api/units');
  }

  addUnit(name: string) {
    return this.http.post<{ name: string }>('/api/units', { name });
  }
}
