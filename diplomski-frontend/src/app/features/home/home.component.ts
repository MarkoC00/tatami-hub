import { Component, OnInit, computed, signal, inject, ChangeDetectionStrategy, DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../shared/components/card/card.component';
import { TurnirService } from '../../core/services/turnir.service';
import { StatusTurnira } from '../../core/models/turnir.model';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { AuthService } from '../../core/services/auth.service';
import { DatePipe } from '@angular/common';
import { prikazStatusaTurnira, vrstaStatusaTurnira } from '../../core/utils/status-turnira';

@Component({
  selector: 'app-home',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardComponent, LoadingComponent, DatePipe],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  private turnirService = inject(TurnirService);
  public auth = inject(AuthService);
  private destroyRef = inject(DestroyRef);

  readonly ucitavanjeTurnira = computed(() => this.turnirService.ucitavanje());

  /** Najviše 4 turnira po sekciji. */
  private static readonly MAX_PO_SEKCIJI = 4;

  /**
   * Nadolazeći: prvo turniri sa statusom "Prijave aktivne" / "Prijave zatvorene" (najbliži prvi);
   * ako ih je manje od 4, dopunjuje se najbližim turnirima sa statusom "Prijave od …".
   * Izabrani turniri se prikazuju po datumu održavanja — najbliži levo.
   */
  readonly turniri = computed(() => {
    const max = HomeComponent.MAX_PO_SEKCIJI;
    const odobreni = this.turnirService.turniri()
      .filter(t => t.status === StatusTurnira.Aktivan)
      .sort((a, b) => vreme(a.datumOdrzavanja) - vreme(b.datumOdrzavanja));
    const prijaveTraju = odobreni.filter(t => ['aktivne', 'zatvorene'].includes(vrstaStatusaTurnira(t)));
    const prijaveUskoro = odobreni.filter(t => vrstaStatusaTurnira(t) === 'uskoro');
    return [...prijaveTraju.slice(0, max), ...prijaveUskoro]
      .slice(0, max)
      .sort((a, b) => vreme(a.datumOdrzavanja) - vreme(b.datumOdrzavanja));
  });

  /** Završeni: turniri sa statusom "Turnir završen"; poslednji održan prvi. */
  readonly zavrsenirTurniri = computed(() =>
    this.turnirService.turniri()
      .filter(t => vrstaStatusaTurnira(t) === 'zavrsen')
      .sort((a, b) => vreme(b.datumOdrzavanja) - vreme(a.datumOdrzavanja))
      .slice(0, HomeComponent.MAX_PO_SEKCIJI)
  );

  statistike = signal<{ aktivniTurniri: number; ukupnoKlubova: number; ukupnoTakmicara: number } | null>(null);

  ngOnInit(): void {
    this.turnirService.ucitajSveTurnire();
    this.turnirService.getStatistike()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({ next: s => this.statistike.set(s) });
  }

  /** Status za badge (Turnir završen / U toku / Prijave od … / Prijave aktivne / Prijave zatvorene). */
  readonly prikazStatusa = prikazStatusaTurnira;
}

/** Datum u milisekundama (za sortiranje). */
function vreme(d: string | Date): number {
  return new Date(d).getTime();
}
