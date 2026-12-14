import { Component, OnInit, DestroyRef, inject, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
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
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './klub-detail.component.html',
  styleUrl: './klub-detail.component.css'
})
export class KlubDetailComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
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
    this.route.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(params => {
      if (params['id']) {
        this.ucitajKlub(parseInt(params['id']));
      }
    });
  }

  ucitajKlub(id: number): void {
    this.ucitava = true;
    this.klubService.uzmiKlubPoId(id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (klub) => {
        this.klub = klub;
        this.ucitajTakmicara(id);
        this.cdr.markForCheck();
      },
      error: () => {
        this.greska = true;
        this.ucitava = false;
        this.cdr.markForCheck();
      }
    });
  }

  ucitajTakmicara(klubId: number): void {
    this.takmicarService.uzmiTakmicareZaKlub(klubId).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (takmicari) => {
        this.takmicari = takmicari;
        this.ucitava = false;
        this.cdr.markForCheck();
      },
      error: () => {
        this.ucitava = false;
        this.toast.show('Greška pri učitavanju takmičara.', 'error');
        this.cdr.markForCheck();
      }
    });
  }
}
