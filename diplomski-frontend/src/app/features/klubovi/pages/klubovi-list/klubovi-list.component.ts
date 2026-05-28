import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { KlubService } from '../../../../core/services/klub.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Klub } from '../../../../core/models/klub.model';

@Component({
  selector: 'app-klubowi-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    LoadingComponent
  ],
  templateUrl: './klubovi-list.component.html',
  styleUrl: './klubovi-list.component.css'
})
export class KlubowiListComponent implements OnInit {
  klubovi: Klub[] = [];
  filtriraniKlubovi: Klub[] = [];
  ucitava = false;
  termPretraga = '';

  constructor(private klubService: KlubService, private toast: ToastService) { }

  ngOnInit(): void {
    this.ucitajKlubove();
  }

  ucitajKlubove(): void {
    this.ucitava = true;
    this.klubService.ucitajSveKlubove();
    this.klubService.uzmiSveKlubove().subscribe({
      next: (klubovi) => {
        this.klubovi = klubovi;
        this.primeniFiltre();
        this.ucitava = false;
      },
      error: () => {
        this.ucitava = false;
        this.toast.show('Greška pri učitavanju klubova.', 'error');
      }
    });
  }

  primeniFiltre(): void {
    this.filtriraniKlubovi = this.klubovi.filter(k =>
      k.naziv.toLowerCase().includes(this.termPretraga.toLowerCase()) ||
      k.grad.toLowerCase().includes(this.termPretraga.toLowerCase())
    );
  }

  priPromeniPretragu(termin: string): void {
    this.termPretraga = termin;
    this.primeniFiltre();
  }
}
