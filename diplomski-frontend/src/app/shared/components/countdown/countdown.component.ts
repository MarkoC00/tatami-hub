import { Component, OnDestroy, OnInit, signal, computed, input, ChangeDetectionStrategy } from '@angular/core';

interface OdbrojavanjeSegmenti {
  istekao: boolean;
  dani: number;
  sati: number;
  minuti: number;
  sekunde: number;
}

@Component({
  selector: 'app-countdown',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    <div class="countdown" [class.istekao]="segmenti().istekao">
      @if (!segmenti().istekao) {
        @if (oznaka()) {
          <span class="label">{{ oznaka() }}</span>
        }
        <span class="seg"
          ><strong>{{ segmenti().dani }}</strong> d</span
        >
        <span class="seg"
          ><strong>{{ pad(segmenti().sati) }}</strong> h</span
        >
        <span class="seg"
          ><strong>{{ pad(segmenti().minuti) }}</strong> m</span
        >
        <span class="seg"
          ><strong>{{ pad(segmenti().sekunde) }}</strong> s</span
        >
      } @else {
        <span class="label">{{ porukaIsteka() }}</span>
      }
    </div>
  `,
  styles: [
    `
      .countdown {
        display: inline-flex;
        align-items: center;
        gap: 0.5rem;
        font-size: 0.85rem;
        padding: 0.35rem 0.75rem;
        background: rgba(33, 150, 243, 0.12);
        color: #64b5f6;
        border: 1px solid rgba(33, 150, 243, 0.3);
        border-radius: 99px;
      }
      .countdown.istekao {
        background: rgba(244, 67, 54, 0.1);
        color: #ef9a9a;
        border-color: rgba(244, 67, 54, 0.25);
      }
      .label {
        font-weight: 600;
      }
      .seg strong {
        font-variant-numeric: tabular-nums;
        font-weight: 700;
      }
    `,
  ],
})
export class CountdownComponent implements OnInit, OnDestroy {
  ciljniDatum = input.required<string | Date>();
  oznaka = input('Prijave se zatvaraju za');
  porukaIsteka = input('Prijave su zatvorene');

  private sada = signal(Date.now());
  private timerId?: ReturnType<typeof setInterval>;

  segmenti = computed<OdbrojavanjeSegmenti>(() => {
    const cilj = new Date(this.ciljniDatum()).getTime();
    const diff = cilj - this.sada();
    if (isNaN(cilj) || diff <= 0) {
      return { istekao: true, dani: 0, sati: 0, minuti: 0, sekunde: 0 };
    }
    const dani = Math.floor(diff / 86_400_000);
    const sati = Math.floor((diff % 86_400_000) / 3_600_000);
    const minuti = Math.floor((diff % 3_600_000) / 60_000);
    const sekunde = Math.floor((diff % 60_000) / 1_000);
    return { istekao: false, dani, sati, minuti, sekunde };
  });

  ngOnInit(): void {
    this.timerId = setInterval(() => this.sada.set(Date.now()), 1000);
  }

  ngOnDestroy(): void {
    if (this.timerId) clearInterval(this.timerId);
  }

  pad(n: number): string {
    return n.toString().padStart(2, '0');
  }
}
