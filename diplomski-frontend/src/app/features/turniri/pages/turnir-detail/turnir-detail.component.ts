import { Component, OnInit, inject, ChangeDetectionStrategy, ChangeDetectorRef, DestroyRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { ActivatedRoute } from '@angular/router';
import { Turnir, StatusTurnira } from '../../../../core/models/turnir.model';
import { TurnirService } from '../../../../core/services/turnir.service';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { TurnirInfoComponent } from './components/turnir-info/turnir-info.component';
import { PrijavaFormaComponent } from './components/prijava-forma/prijava-forma.component';
import { EkipePrikazComponent } from './components/ekipe-prikaz/ekipe-prikaz.component';
import { ZrebPrikazComponent } from './components/zreb-prikaz/zreb-prikaz.component';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-turnir-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink,
    LoadingComponent,
    AlertComponent,
    TurnirInfoComponent,
    PrijavaFormaComponent,
    EkipePrikazComponent,
    ZrebPrikazComponent,
  ],
  templateUrl: './turnir-detail.component.html',
  styleUrl: './turnir-detail.component.css'
})
export class TurnirDetailComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  private route = inject(ActivatedRoute);
  private turnirService = inject(TurnirService);
  public auth = inject(AuthService);

  turnir: Turnir | null = null;
  ucitava = false;
  greska = false;
  StatusTurnira = StatusTurnira;

  ngOnInit(): void {
    this.route.params.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(params => {
      if (params['id']) this.ucitajTurnir(parseInt(params['id']));
    });
  }

  private ucitajTurnir(id: number): void {
    this.ucitava = true;
    this.greska = false;
    this.turnir = null;
    this.turnirService.uzmiTurnirPoId(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: t => { this.turnir = t; this.ucitava = false; this.cdr.markForCheck(); },
        error: () => { this.greska = true; this.ucitava = false; this.cdr.markForCheck(); }
      });
  }
}
