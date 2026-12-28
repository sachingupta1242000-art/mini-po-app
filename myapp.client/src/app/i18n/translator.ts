import { Injectable, Pipe, PipeTransform, inject, signal } from '@angular/core';
import { Language, TextKey, texts } from './texts';

const STORAGE_KEY = 'language';

@Injectable({ providedIn: 'root' })
export class Translator {
  readonly language = signal<Language>('en');

  constructor() {
    const saved = localStorage.getItem(STORAGE_KEY);
    this.use(saved && saved in texts ? (saved as Language) : 'en');
  }

  use(language: Language) {
    this.language.set(language);
    localStorage.setItem(STORAGE_KEY, language);
    document.documentElement.lang = language;
  }

  // text('supplierAdded', 'Tata') mein {name} ki jagah Tata aa jata hai
  text(key: TextKey, name = '') {
    return texts[this.language()][key].replace('{name}', () => name);
  }
}

// HTML mein use: {{ 'suppliers' | t }}
// pure: false isliye ki bhasha badalte hi text bhi badle
@Pipe({ name: 't', standalone: false, pure: false })
export class TranslatePipe implements PipeTransform {
  private readonly translator = inject(Translator);

  transform(key: TextKey, name = '') {
    return this.translator.text(key, name);
  }
}
