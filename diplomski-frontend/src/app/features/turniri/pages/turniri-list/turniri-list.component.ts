import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Turnir, StatusTurnira } from '../../../../core/models/turnir.model';
import {AuthService} from "../../../../core/services/auth.service";

@Component({
  selector: 'app-turniri-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    LoadingComponent
  ],
  templateUrl: './turniri-list.component.html',
  styleUrl: './turniri-list.component.css'
})
export class TurniriListComponent implements OnInit {
  turniri: Turnir[] = [];
  filtriraniTurniri: Turnir[] = [];
  ucitava = false;
  termPretraga = '';

  constructor(private turnirService: TurnirService, private toast: ToastService, public auth: AuthService) { }

  ngOnInit(): void {
    this.ucitajTurnire();
  }

  ucitajTurnire(): void {
    this.ucitava = true;
    this.turnirService.ucitajSveTurnire();
    this.turnirService.uzmiSveTurnire().subscribe({
      next: (turniri) => {
        this.turniri = turniri;
        this.primeniFiltre();
        this.ucitava = false;
      },
      error: () => {
        this.ucitava = false;
        this.toast.show('Greška pri učitavanju turnira.', 'error');
      }
    });
  }

  primeniFiltre(): void {
    this.filtriraniTurniri = this.turniri.filter(t =>
      t.naziv.toLowerCase().includes(this.termPretraga.toLowerCase()) ||
      t.grad.toLowerCase().includes(this.termPretraga.toLowerCase())
    );
  }

  priPromeniPretragu(termin: string): void {
    this.termPretraga = termin;
    this.primeniFiltre();
  }

  statusTurnira(turnir: Turnir): string {
    if (turnir.status === StatusTurnira.Zavrsen) return 'Završen';
    if (turnir.status === StatusTurnira.UToku) return 'U toku';

    const now = new Date();
    const krajPrijava = new Date(turnir.datumZavrsetkaPrijave);
    const datumTurnira = new Date(turnir.datumOdrzavanja);

    if (now > krajPrijava && now < datumTurnira) return 'Prijave zatvorene';
    if (now > datumTurnira) return 'Završen';
    return 'Aktivna prijava';
  }
}
