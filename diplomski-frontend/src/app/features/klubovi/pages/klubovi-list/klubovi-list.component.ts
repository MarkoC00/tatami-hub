import { Component, OnInit, computed, signal, inject, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { SkeletonComponent } from '../../../../shared/components/skeleton/skeleton.component';
import { PaginacijaComponent } from '../../../../shared/components/paginacija/paginacija.component';
import { PraznoStanjeComponent } from '../../../../shared/components/prazno-stanje/prazno-stanje.component';
import { KlubService } from '../../../../core/services/klub.service';

const VELICINA_STRANE = 20;

@Component({
  selector: 'app-klubowi-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardComponent, SkeletonComponent, PaginacijaComponent, PraznoStanjeComponent],
  templateUrl: './klubovi-list.component.html',
  styleUrl: './klubovi-list.component.css'
})
export class KlubowiListComponent implements OnInit {
  private klubService = inject(KlubService);

  termPretraga = signal('');
  trenutnaStranica = signal(1);
  readonly VELICINA_STRANE = VELICINA_STRANE;

  readonly ucitava = computed(() => this.klubService.ucitavanje());

  readonly filtriraniKlubovi = computed(() => {
    const q = this.termPretraga().toLowerCase();
    return this.klubService.klubovi().filter(k =>
      k.naziv.toLowerCase().includes(q) || k.grad.toLowerCase().includes(q)
    );
  });

  readonly stranicaKlubovi = computed(() => {
    const s = this.trenutnaStranica();
    return this.filtriraniKlubovi().slice((s - 1) * VELICINA_STRANE, s * VELICINA_STRANE);
  });

  ngOnInit(): void {
    this.klubService.ucitajSveKlubove();
  }

  priPromeniPretragu(termin: string): void {
    this.termPretraga.set(termin);
    this.trenutnaStranica.set(1);
  }
}
