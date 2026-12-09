import { AfterViewInit, Directive, ElementRef, inject } from '@angular/core';

/** Stavlja fokus na element čim se prikaže (npr. input koji se otvara klikom na ćeliju). */
@Directive({
  selector: '[appAutoFokus]',
  standalone: true,
})
export class AutoFokusDirective implements AfterViewInit {
  private element = inject<ElementRef<HTMLElement>>(ElementRef);

  ngAfterViewInit(): void {
    this.element.nativeElement.focus();
  }
}
