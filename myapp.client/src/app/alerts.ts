import { Injectable, inject } from '@angular/core';
import Swal from 'sweetalert2';
import { TextKey } from './i18n/texts';
import { Translator } from './i18n/translator';

// Poori app ke SweetAlert messages yahin se aate hain
@Injectable({ providedIn: 'root' })
export class Alerts {
  private readonly translator = inject(Translator);

  // Upar right corner mein chhota message, 2.5 second baad khud band hota hai
  success(key: TextKey, name = '') {
    Swal.fire({
      target: this.target(),
      toast: true,
      position: 'top-end',
      icon: 'success',
      title: this.escape(this.translator.text(key, name)),
      showConfirmButton: false,
      timer: 2500,
      timerProgressBar: true,
    });
  }

  error(key: TextKey, name = '') {
    Swal.fire({
      target: this.target(),
      icon: 'error',
      title: this.translator.text('error'),
      text: this.translator.text(key, name),
      confirmButtonColor: 'var(--primary)',
    });
  }

  // Chhota popup jisme user ek text likhta hai. Cancel kare to null.
  async askText(title: TextKey, hint: TextKey, invalid: TextKey, maxLength: number, button: TextKey = 'save'): Promise<string | null> {
    const result = await Swal.fire({
      target: this.target(),
      title: this.translator.text(title),
      input: 'text',
      inputPlaceholder: this.translator.text(hint),
      inputAttributes: { maxlength: String(maxLength), 'aria-label': this.translator.text(title) },
      inputValidator: (value) => (value.trim() ? null : this.translator.text(invalid)),
      showCancelButton: true,
      confirmButtonText: this.translator.text(button),
      cancelButtonText: this.translator.text('cancel'),
      confirmButtonColor: 'var(--primary)',
    });
    return result.isConfirmed ? result.value.trim() : null;
  }

  // User Delete dabaye to true, Cancel kare to false
  confirmDelete(name: string) {
    return this.confirm('confirmTitle', 'confirmText', 'delete', name);
  }

  confirmDeactivate(name: string) {
    return this.confirm('deactivateTitle', 'deactivateText', 'deactivate', name);
  }

  // In approval PO ko badalne ya delete karne se pehle
  confirmWithdraw(name: string, next: 'edit' | 'delete') {
    return next === 'edit'
      ? this.confirm('withdrawTitle', 'withdrawEditText', 'withdrawAndEdit', name)
      : this.confirm('confirmTitle', 'withdrawDeleteText', 'delete', name);
  }

  private async confirm(title: TextKey, text: TextKey, button: TextKey, name: string) {
    const result = await Swal.fire({
      target: this.target(),
      icon: 'warning',
      title: this.translator.text(title),
      text: this.translator.text(text, name),
      showCancelButton: true,
      confirmButtonText: this.translator.text(button),
      cancelButtonText: this.translator.text('cancel'),
      confirmButtonColor: '#b3261e',
      focusCancel: true,
    });
    return result.isConfirmed;
  }

  // Khula hua <dialog> sabse upar hota hai, isliye alert usi ke andar dikhana padta hai
  private target(): HTMLElement {
    return document.querySelector<HTMLElement>('dialog[open]') ?? document.body;
  }

  // SweetAlert title ko HTML maanta hai, isliye naam ko plain text banate hain
  private escape(text: string) {
    const box = document.createElement('div');
    box.textContent = text;
    return box.innerHTML;
  }
}
