import { Component, inject, ChangeDetectionStrategy } from '@angular/core';
import { DIALOG_DATA, DialogRef } from '@angular/cdk/dialog';

export interface PotvrdaDialogPodaci {
  naslov?: string;
  poruka: string;
  potvrdiTekst?: string;
  otkaziTekst?: string;
  opasnost?: boolean;
}

@Component({
  selector: 'app-potvrda-dialog',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    <div class="dialog-omotac">
      @if (podaci.naslov) {
        <p class="dialog-naslov">{{ podaci.naslov }}</p>
      }
      <p class="dialog-poruka">{{ podaci.poruka }}</p>
      <div class="dialog-akcije">
        <button class="btn btn-secondary btn-sm" (click)="ref.close(false)">
          {{ podaci.otkaziTekst ?? 'Odustani' }}
        </button>
        <button
          class="btn btn-sm"
          [class.btn-danger]="podaci.opasnost !== false"
          [class.btn-primary]="podaci.opasnost === false"
          (click)="ref.close(true)"
        >
          {{ podaci.potvrdiTekst ?? 'Potvrdi' }}
        </button>
      </div>
    </div>
  `,
  styles: [`
    .dialog-omotac { background: var(--bg-secondary); border: 1px solid rgba(255,255,255,0.1); border-radius: 12px; padding: 1.5rem; min-width: 300px; max-width: 420px; }
    .dialog-naslov { font-weight: 700; font-size: 1.05rem; margin: 0 0 0.5rem; color: var(--text-primary); }
    .dialog-poruka { color: var(--text-secondary); margin: 0 0 1.25rem; line-height: 1.5; }
    .dialog-akcije { display: flex; gap: 0.75rem; justify-content: flex-end; }
  `],
})
export class PotvrdaDialogComponent {
  podaci = inject<PotvrdaDialogPodaci>(DIALOG_DATA);
  ref = inject(DialogRef<boolean>);
}
