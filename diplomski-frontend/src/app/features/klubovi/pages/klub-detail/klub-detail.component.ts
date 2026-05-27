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
  loading = false;
  error = false;

  constructor(
    private route: ActivatedRoute,
    private klubService: KlubService,
    private takmicarService: TakmicarService,
    private toast: ToastService
  ) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.loadKlub(parseInt(params['id']));
      }
    });
  }

  loadKlub(id: number): void {
    this.loading = true;
    this.klubService.getKlubById(id).subscribe({
      next: (klub) => {
        this.klub = klub;
        this.loadTakmicari(id);
      },
      error: (err) => {
        console.error('Error loading club:', err);
        this.error = true;
        this.loading = false;
      }
    });
  }

  loadTakmicari(klubId: number): void {
    this.takmicarService.getTakmicarByKlubId(klubId).subscribe({
      next: (takmicari) => {
        this.takmicari = takmicari;
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.toast.show('Greška pri učitavanju takmičara.', 'error');
      }
    });
  }
}
