import { Directive, HostListener, inject } from '@angular/core';
import { NgForm, FormGroupDirective } from '@angular/forms';

@Directive({
  selector: 'form[blurValidacija]',
  standalone: true,
})
export class BlurValidacijaDirective {
  private forma = inject(NgForm, { optional: true }) ?? inject(FormGroupDirective, { optional: true });

  @HostListener('focusout', ['$event.target'])
  onFocusOut(el: EventTarget | null): void {
    if (!(el instanceof HTMLElement)) return;
    if (!this.forma?.control) return;
    const name = el.getAttribute('formControlName') ?? el.getAttribute('name');
    if (!name) return;
    const ctrl = this.forma.control.get(name);
    ctrl?.markAsTouched();
  }
}
