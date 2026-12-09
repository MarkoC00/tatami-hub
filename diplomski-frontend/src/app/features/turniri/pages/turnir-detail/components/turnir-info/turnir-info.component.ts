import { Component, OnInit, input, inject, ChangeDetectionStrategy, ChangeDetectorRef, DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { DatePipe } from '@angular/common';
import { Turnir, StatusTurnira } from '../../../../../../core/models/turnir.model';
import { TurnirService } from '../../../../../../core/services/turnir.service';
import { CardComponent } from '../../../../../../shared/components/card/card.component';
import { CountdownComponent } from '../../../../../../shared/components/countdown/countdown.component';
import { prikazStatusaTurnira } from '../../../../../../core/utils/status-turnira';

import { prikazKotizacije } from '../../../../../../core/utils/kotizacija';

@Component({
  selector: 'app-turnir-info',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardComponent, CountdownComponent, DatePipe],
  templateUrl: './turnir-info.component.html',
  styleUrl: './turnir-info.component.css',
})
export class TurnirInfoComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  private turnirService = inject(TurnirService);

  turnir = input.required<Turnir>();

  ucesnici: { ukupnoTakmicara: number; ukupnoKlubova: number; klubovi: { naziv: string; brojTakmicara: number }[] } | null = null;

  StatusTurnira = StatusTurnira;
  /** Status za badge (Turnir završen / U toku / Prijave od … / Prijave aktivne / Prijave zatvorene). */
  readonly prikazStatusa = prikazStatusaTurnira;

  ngOnInit(): void {
    this.turnirService.getUcesnici(this.turnir().id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: u => { this.ucesnici = u as typeof this.ucesnici; this.cdr.markForCheck(); },
        error: () => {}
      });
  }

  daniDoTurnira(): number {
    const diff = new Date(this.turnir().datumOdrzavanja).getTime() - Date.now();
    return Math.ceil(diff / (1000 * 3600 * 24));
  }

  readonly prikazKotizacije = prikazKotizacije;
}
