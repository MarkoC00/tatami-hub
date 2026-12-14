import { Component, OnInit, input, DestroyRef, inject, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { TurnirService } from '../../../../core/services/turnir.service';
import { Turnir } from '../../../../core/models/turnir.model';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';

@Component({
  selector: 'app-organizovani-turniri',
  standalone: true,
  imports: [CommonModule, LoadingComponent, AlertComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './organizovani-turniri.component.html'
})
export class OrganizovaniTurniriComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  mojKlubId = input<number | null>(null);

  turniri: Turnir[] = [];
  ucitavanjeTurnira = false;
  greskaTurnira = '';

  izabraniTurnir: Turnir | null = null;
  prijave: any[] = [];
  ucitavanjePrijava = false;
  greskaPrijava = '';

  constructor(private turnirService: TurnirService) {}

  ngOnInit(): void {
    this.ucitajOrganizovaneTurnire();
  }

  ucitajOrganizovaneTurnire(): void {
    this.ucitavanjeTurnira = true;
    this.greskaTurnira = '';
    this.turnirService.getOrganizovaniTurniri().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: t => { this.turniri = t; this.ucitavanjeTurnira = false; this.cdr.markForCheck(); },
      error: () => { this.greskaTurnira = 'Greška pri učitavanju turnira.'; this.ucitavanjeTurnira = false; this.cdr.markForCheck(); }
    });
  }

  izaberiTurnir(t: Turnir): void {
    if (this.izabraniTurnir?.id === t.id) {
      this.izabraniTurnir = null;
      this.prijave = [];
      return;
    }
    this.izabraniTurnir = t;
    this.ucitavanjePrijava = true;
    this.greskaPrijava = '';
    this.prijave = [];
    this.turnirService.getPrijaveZaTurnir(t.id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: p => {
        this.prijave = this.mojKlubId()
          ? p.filter((prijava: any) => prijava.klubId !== this.mojKlubId())
          : p;
        this.ucitavanjePrijava = false;
        this.cdr.markForCheck();
      },
      error: () => { this.greskaPrijava = 'Greška pri učitavanju prijava.'; this.ucitavanjePrijava = false; this.cdr.markForCheck(); }
    });
  }

  oznakaTipaPrijave(tip: string): string {
    const mapa: Record<string, string> = {
      PojedinacneKate: 'Ind. Kate',
      PojedinacneBorbe: 'Ind. Borbe',
      EkipnoKate: 'Ekip. Kate',
      EkipnoBorbe: 'Ekip. Borbe'
    };
    return mapa[tip] ?? tip;
  }
}
