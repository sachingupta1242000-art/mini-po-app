import { Component, inject } from '@angular/core';
import { Language, languages } from './texts';
import { Translator } from './translator';

@Component({
  selector: 'app-language-select',
  standalone: false,
  template: `
    <select #box [attr.aria-label]="'language' | t" (change)="change(box.value)">
      @for (item of languages; track item.code) {
        <option [value]="item.code" [selected]="item.code === translator.language()">{{ item.label }}</option>
      }
    </select>
  `,
})
export class LanguageSelect {
  readonly translator = inject(Translator);
  readonly languages = languages;

  change(code: string) {
    this.translator.use(code as Language);
  }
}
