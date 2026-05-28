import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { KlubService } from '../../../../core/services/klub.service';
import { TakmicarService } from '../../../../core/services/takmicar.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Klub } from '../../../../core/models/klub.model';
import { Takmicar } from '../../../../core/models/takmicar.model';

@Component({
  selector: 'app-klub-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    LoadingComponent,
    AlertComponent
  ],
  templateUrl: './klub-detail.component.html',
  styleUrl: './klub-detail.component.css'
})
export class KlubDetailComponent implements OnInit {
  klub: Klub | null = null;
  takmicari: Takmicar[] = [];
  ucitava = false;
  greska = false;

  constructor(
    private route: ActivatedRoute,
    private klubService: KlubService,
    private takmicarService: TakmicarService,
    private toast: ToastService
  ) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.ucitajKlub(parseInt(params['id']));
      }
    });
  }

  ucitajKlub(id: number): void {
    this.ucitava = true;
    this.klubService.uzmiKlubPoId(id).subscribe({
      next: (klub) => {
        this.klub = klub;
        this.ucitajTakmicara(id);
      },
      error: () => {
        this.greska = true;
        this.ucitava = false;
      }
    });
  }

  ucitajTakmicara(klubId: number): void {
    this.takmicarService.uzmiTakmicareZaKlub(klubId).subscribe({
      next: (takmicari) => {
        this.takmicari = takmicari;
        this.ucitava = false;
      },
      error: () => {
        this.ucitava = false;
        this.toast.show('Greška pri učitavanju takmičara.', 'error');
      }
    });
  }
}
