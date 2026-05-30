import { Component, OnInit, computed, signal, inject, ChangeDetectionStrategy, DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../shared/components/card/card.component';
import { TurnirService } from '../../core/services/turnir.service';
import { Turnir, StatusTurnira } from '../../core/models/turnir.model';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { AuthService } from '../../core/services/auth.service';
import { DatePipe } from '@angular/common';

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

  readonly turniri = computed(() =>
    this.turnirService.turniri()
      .filter(t => t.status !== StatusTurnira.Zavrsen)
      .slice(0, 3)
  );

  readonly zavrsenirTurniri = computed(() =>
    this.turnirService.turniri()
      .filter(t => t.status === StatusTurnira.Zavrsen)
      .slice(0, 3)
  );

  statistike = signal<{ aktivniTurniri: number; ukupnoKlubova: number; ukupnoTakmicara: number } | null>(null);

  ngOnInit(): void {
    this.turnirService.ucitajSveTurnire();
    this.turnirService.getStatistike()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({ next: s => this.statistike.set(s) });
  }

  statusTurnira(turnir: Turnir): string {
    const now = new Date();
    const pocetakPrijava = new Date(turnir.datumPocetkaPrijave);
    const krajPrijava = new Date(turnir.datumZavrsetkaPrijave);
    const datumTurnira = new Date(turnir.datumOdrzavanja);
    if (now < pocetakPrijava) return 'Prijave nisu otvorene';
    if (now > krajPrijava && now < datumTurnira) return 'Prijave zatvorene';
    return 'Aktivna prijava';
  }
}
