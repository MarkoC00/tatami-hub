import { Component, input, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-prazno-stanje',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink],
  template: `
    <div class="prazno-stanje">
      @if (ikona()) {
        <span class="prazno-ikona">{{ ikona() }}</span>
      }
      <h3 class="prazno-naslov">{{ naslov() }}</h3>
      @if (poruka()) {
        <p class="prazno-poruka">{{ poruka() }}</p>
      }
      @if (ctaTekst() && ctaRuta()) {
        <a [routerLink]="ctaRuta()" class="btn btn-primary">{{ ctaTekst() }}</a>
      }
    </div>
  `,
  styles: [`
    .prazno-stanje { text-align: center; padding: 3rem 2rem; display: flex; flex-direction: column; align-items: center; gap: 0.75rem; }
    .prazno-ikona { font-size: 3rem; opacity: 0.4; }
    .prazno-naslov { font-size: 1.25rem; color: var(--text-secondary); margin: 0; }
    .prazno-poruka { color: var(--text-secondary); opacity: 0.7; margin: 0; font-size: 0.9rem; }
    .btn { margin-top: 0.5rem; }
  `],
})
export class PraznoStanjeComponent {
  naslov = input.required<string>();
  poruka = input<string>();
  ikona = input<string>();
  ctaTekst = input<string>();
  ctaRuta = input<string>();
}
