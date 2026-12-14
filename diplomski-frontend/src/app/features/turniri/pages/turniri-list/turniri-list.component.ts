import { Component, OnInit, computed, signal, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { SkeletonComponent } from '../../../../shared/components/skeleton/skeleton.component';
import { PaginacijaComponent } from '../../../../shared/components/paginacija/paginacija.component';
import { PraznoStanjeComponent } from '../../../../shared/components/prazno-stanje/prazno-stanje.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { AuthService } from '../../../../core/services/auth.service';
import { DatePipe } from '@angular/common';
import { prikazStatusaTurnira, sortirajTurnireZaListu } from '../../../../core/utils/status-turnira';

const VELICINA_STRANE = 20;

@Component({
  selector: 'app-turniri-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardComponent, DatePipe, SkeletonComponent, PaginacijaComponent, PraznoStanjeComponent],
  templateUrl: './turniri-list.component.html',
  styleUrl: './turniri-list.component.css'
})
export class TurniriListComponent implements OnInit {
  private turnirService = inject(TurnirService);
  public auth = inject(AuthService);

  termPretraga = signal('');
  trenutnaStranica = signal(1);
  readonly VELICINA_STRANE = VELICINA_STRANE;

  readonly ucitava = computed(() => this.turnirService.ucitavanje());

  /** Pretraga, pa redosled: mogu da se pokrenu → prijave aktivne → prijave od … → završeni. */
  readonly filtriraniTurniri = computed(() => {
    const q = this.termPretraga().toLowerCase();
    return sortirajTurnireZaListu(
      this.turnirService.turniri().filter(t =>
        t.naziv.toLowerCase().includes(q) || t.grad.toLowerCase().includes(q)
      )
    );
  });

  readonly stranicaTurniri = computed(() => {
    const s = this.trenutnaStranica();
    return this.filtriraniTurniri().slice((s - 1) * VELICINA_STRANE, s * VELICINA_STRANE);
  });

  ngOnInit(): void {
    this.turnirService.ucitajSveTurnire();
  }

  priPromeniPretragu(termin: string): void {
    this.termPretraga.set(termin);
    this.trenutnaStranica.set(1);
  }

  /** Status za badge (Turnir završen / U toku / Prijave od … / Prijave aktivne / Prijave zatvorene). */
  readonly prikazStatusa = prikazStatusaTurnira;
}
