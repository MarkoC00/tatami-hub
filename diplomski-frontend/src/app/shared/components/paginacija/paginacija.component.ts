import { Component, input, output, computed, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-paginacija',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    @if (ukupnoStranica() > 1) {
      <div class="paginacija">
        <button class="pag-btn" [disabled]="trenutnaStranica() <= 1" (click)="promena.emit(trenutnaStranica() - 1)">‹</button>
        @for (s of stranice(); track s) {
          <button
            class="pag-btn"
            [class.aktivna]="s === trenutnaStranica()"
            (click)="promena.emit(s)"
          >{{ s }}</button>
        }
        <button class="pag-btn" [disabled]="trenutnaStranica() >= ukupnoStranica()" (click)="promena.emit(trenutnaStranica() + 1)">›</button>
        <span class="pag-info">{{ trenutnaStranica() }} / {{ ukupnoStranica() }}</span>
      </div>
    }
  `,
  styles: [`
    .paginacija { display: flex; align-items: center; gap: 0.25rem; justify-content: center; padding: 1rem 0; flex-wrap: wrap; }
    .pag-btn { min-width: 36px; height: 36px; padding: 0 0.5rem; background: var(--bg-secondary); border: 1px solid rgba(255,255,255,0.1); border-radius: 6px; color: var(--text-primary); cursor: pointer; font-size: 0.9rem; transition: background 0.15s; }
    .pag-btn:hover:not(:disabled) { background: rgba(196,30,58,0.15); border-color: var(--primary-red); }
    .pag-btn.aktivna { background: var(--primary-red); border-color: var(--primary-red); color: #fff; font-weight: 700; }
    .pag-btn:disabled { opacity: 0.35; cursor: default; }
    .pag-info { color: var(--text-secondary); font-size: 0.85rem; margin-left: 0.5rem; }
  `],
})
export class PaginacijaComponent {
  ukupno = input.required<number>();
  velicinaStrane = input(20);
  trenutnaStranica = input(1);
  promena = output<number>();

  readonly ukupnoStranica = computed(() => Math.max(1, Math.ceil(this.ukupno() / this.velicinaStrane())));

  readonly stranice = computed(() => {
    const uk = this.ukupnoStranica();
    const tr = this.trenutnaStranica();
    const opseg = 2;
    const stranice: number[] = [];
    for (let i = Math.max(1, tr - opseg); i <= Math.min(uk, tr + opseg); i++) {
      stranice.push(i);
    }
    return stranice;
  });
}
