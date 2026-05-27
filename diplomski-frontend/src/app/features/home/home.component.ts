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
  loadingTurniri = false;
  loadingKlubovi = false;
  statistike: { aktivniTurniri: number; ukupnoKlubova: number; ukupnoTakmicara: number } | null = null;

  constructor(
    private turnirService: TurnirService,
    private klubService: KlubService
  ) { }

  ngOnInit(): void {
    this.loadTurniri();
    this.loadKlubovi();
    this.loadStatistike();
  }

  loadStatistike(): void {
    this.turnirService.getStatistike().subscribe({
      next: (s) => { this.statistike = s; },
      error: (err) => { console.error('Error loading statistics:', err); }
    });
  }

  loadTurniri(): void {
    this.loadingTurniri = true;
    this.turnirService.getAllTurniri().subscribe({
      next: (turniri) => {
        this.turniri = turniri.slice(0, 3); // Show latest 3
        this.loadingTurniri = false;
      },
      error: (err) => {
        console.error('Error loading tournaments:', err);
        this.loadingTurniri = false;
      }
    });
  }

  loadKlubovi(): void {
    this.loadingKlubovi = true;
    this.klubService.getAllKlubovi().subscribe({
      next: (klubovi) => {
        this.klubovi = klubovi.slice(0, 6); // Show first 6
        this.loadingKlubovi = false;
      },
      error: (err) => {
        console.error('Error loading clubs:', err);
        this.loadingKlubovi = false;
      }
    });
  }

  getTournamentStatus(turnir: Turnir): string {
    const now = new Date();
    const regStart = new Date(turnir.datumPocetkaPrijave);
    const regEnd = new Date(turnir.datumZavrsetkaPrijave);
    const tournamentDate = new Date(turnir.datumOdrzavanja);

    if (now < regStart) return 'Prijave nisu otvorene';
    if (now > regEnd && now < tournamentDate) return 'Prijave zatvorene';
    if (now < regStart) return 'Uskoro';
    return 'Aktivna prijava';
  }
}
