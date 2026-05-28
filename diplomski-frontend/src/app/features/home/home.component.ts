import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../shared/components/card/card.component';
import { TurnirService } from '../../core/services/turnir.service';
import { KlubService } from '../../core/services/klub.service';
import { Turnir } from '../../core/models/turnir.model';
import { Klub } from '../../core/models/klub.model';
import { LoadingComponent } from '../../shared/components/loading/loading.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    LoadingComponent
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.css'
})
export class HomeComponent implements OnInit {
  turniri: Turnir[] = [];
  klubovi: Klub[] = [];
  ucitavanjeTurnira = false;
  ucitavanjeKlubova = false;
  statistike: { aktivniTurniri: number; ukupnoKlubova: number; ukupnoTakmicara: number } | null = null;

  constructor(
    private turnirService: TurnirService,
    private klubService: KlubService
  ) { }

  ngOnInit(): void {
    this.ucitajTurnire();
    this.ucitajKlubove();
    this.ucitajStatistike();
  }

  ucitajStatistike(): void {
    this.turnirService.getStatistike().subscribe({
      next: (s) => { this.statistike = s; },
      error: () => {}
    });
  }

  ucitajTurnire(): void {
    this.ucitavanjeTurnira = true;
    this.turnirService.ucitajSveTurnire();
    this.turnirService.uzmiSveTurnire().subscribe({
      next: (turniri: Turnir[]) => {
        this.turniri = turniri.slice(0, 3);
        this.ucitavanjeTurnira = false;
      },
      error: () => {
        this.ucitavanjeTurnira = false;
      }
    });
  }

  ucitajKlubove(): void {
    this.ucitavanjeKlubova = true;
    this.klubService.ucitajSveKlubove();
    this.klubService.uzmiSveKlubove().subscribe({
      next: (klubovi: Klub[]) => {
        this.klubovi = klubovi.slice(0, 6);
        this.ucitavanjeKlubova = false;
      },
      error: () => {
        this.ucitavanjeKlubova = false;
      }
    });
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
