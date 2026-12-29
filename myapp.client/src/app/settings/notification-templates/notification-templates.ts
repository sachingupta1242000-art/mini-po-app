import { HttpClient } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { NonNullableFormBuilder } from '@angular/forms';
import { Alerts } from '../../alerts';
import { TextKey } from '../../i18n/texts';
import { Translator } from '../../i18n/translator';
import { NotificationEvent, events, fillTemplate, isValidTemplate, placeholders } from '../../notification';

interface Template {
  event: NotificationEvent;
  text: string | null;
}

// Settings page ka hissa: bell mein dikhne wale messages
@Component({
  selector: 'app-notification-templates',
  standalone: false,
  styleUrls: ['../../suppliers/supplier-form/supplier-form.css', './notification-templates.css'],
  templateUrl: './notification-templates.html',
})
export class NotificationTemplates implements OnInit {
  private readonly http = inject(HttpClient);
  private readonly alerts = inject(Alerts);
  private readonly translator = inject(Translator);
  private readonly url = '/api/notification-templates';

  readonly events = events;
  readonly placeholders = placeholders;
  private readonly samples = Object.fromEntries(placeholders.map((p) => [p.name, p.sample]));

  readonly ready = signal(false);
  readonly saving = signal(false);
  readonly error = signal<TextKey | ''>('');
  // Buttons isi message mein shabd jodte hain
  readonly selected = signal<NotificationEvent>('Created');

  readonly form = inject(NonNullableFormBuilder).group<Record<NotificationEvent, string>>({
    Created: '',
    Submitted: '',
    Approved: '',
    Rejected: '',
  });

  ngOnInit() {
    this.http.get<Template[]>(this.url).subscribe({
      next: (templates) => {
        for (const { event, text } of templates) this.form.controls[event].setValue(text ?? '');
        this.ready.set(true);
      },
      error: () => this.error.set('serverError'),
    });
  }

  isValid(event: NotificationEvent) {
    return isValidTemplate(event, this.form.controls[event].value);
  }

  allValid() {
    return events.every((event) => this.isValid(event.id));
  }

  preview(event: NotificationEvent, standard: TextKey) {
    return fillTemplate(this.form.controls[event].value.trim() || this.translator.text(standard), this.samples);
  }

  // Cursor jahan hai wahin {supplier} jaisa shabd jodta hai
  insert(name: string) {
    const input = document.getElementById(this.selected()) as HTMLInputElement;
    const { value, selectionStart, selectionEnd, maxLength } = input;
    const word = `{${name}}`;
    const start = selectionStart ?? value.length;
    const text = value.slice(0, start) + word + value.slice(selectionEnd ?? start);
    if (text.length > maxLength) return;

    this.form.controls[this.selected()].setValue(text);
    input.focus();
    input.setSelectionRange(start + word.length, start + word.length);
  }

  save() {
    if (!this.allValid()) return;

    const values = this.form.getRawValue();
    const templates: Template[] = events.map(({ id }) => ({ event: id, text: values[id].trim() || null }));
    this.saving.set(true);
    this.http.put<void>(this.url, templates).subscribe({
      next: () => {
        this.saving.set(false);
        this.alerts.success('templatesSaved');
      },
      error: () => {
        this.saving.set(false);
        this.alerts.error('templatesError');
      },
    });
  }
}
