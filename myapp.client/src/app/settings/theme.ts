import { HttpClient } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { TextKey } from '../i18n/texts';

// Har theme ke colors src/styles.css mein hain.
// Nayi theme jodni ho to teen jagah: yahan, styles.css, aur server ki ThemeDto.
export const themes = [
  { id: 'green', text: 'themeGreen' },
  { id: 'blue', text: 'themeBlue' },
  { id: 'purple', text: 'themePurple' },
  { id: 'copper', text: 'themeCopper' },
  { id: 'graphite', text: 'themeGraphite' },
] as const satisfies readonly { id: string; text: TextKey }[];

export type ThemeId = (typeof themes)[number]['id'];

const STORAGE_KEY = 'theme';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly http = inject(HttpClient);

  readonly current = signal<ThemeId>('green');

  constructor() {
    // Login page par pichhli baar wali theme dikhti hai
    this.apply(localStorage.getItem(STORAGE_KEY));
  }

  // Theme na mile ya galat ho to green
  apply(id: string | null) {
    const theme = themes.find((t) => t.id === id)?.id ?? 'green';
    this.current.set(theme);
    localStorage.setItem(STORAGE_KEY, theme);
    document.documentElement.dataset['theme'] = theme;
  }

  // User ke account mein save, taaki doosre device par bhi yahi theme aaye
  save(theme: ThemeId) {
    return this.http.put<void>('/api/auth/theme', { theme });
  }
}
