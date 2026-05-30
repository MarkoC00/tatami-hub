import {
  Component, OnInit, input, inject, ChangeDetectionStrategy, ChangeDetectorRef, DestroyRef
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { Turnir } from '../../../../../../core/models/turnir.model';
import { Takmicar } from '../../../../../../core/models/takmicar.model';
import { IEkipa, IEkipaKreiranje } from '../../../../../../core/models/ekipa.model';
import { IUzrasnaKategorija } from '../../../../../../core/models/sezona.model';
import { TakmicarService } from '../../../../../../core/services/takmicar.service';
import { EkipaService } from '../../../../../../core/services/ekipa.service';
import { SezonaService } from '../../../../../../core/services/sezona.service';
import { AuthService } from '../../../../../../core/services/auth.service';
import { ToastService } from '../../../../../../core/services/toast.service';
import { GreskaService } from '../../../../../../core/services/greska.service';
import { EkipaFormComponent } from '../../../../components/ekipa-form/ekipa-form.component';

@Component({
  selector: 'app-ekipe-prikaz',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [EkipaFormComponent],
  templateUrl: './ekipe-prikaz.component.html',
  styleUrl: './ekipe-prikaz.component.css',
})
export class EkipePrikazComponent implements OnInit {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  private takmicarService = inject(TakmicarService);
  private ekipaService = inject(EkipaService);
  private sezonaService = inject(SezonaService);
  public auth = inject(AuthService);
  private toast = inject(ToastService);
  private greskaServis = inject(GreskaService);

  turnir = input.required<Turnir>();

  ekipe: IEkipa[] = [];
  uzrasneKategorije: IUzrasnaKategorija[] = [];
  mojeTakmicari: Takmicar[] = [];
  prikaziEkipaForm: 'kata' | 'kumite' | null = null;
  snimanjeEkipe = false;

  ngOnInit(): void {
    this.ucitajEkipe();
    const sezonaId = this.turnir().sezonaId;
    if (sezonaId) this.ucitajUzrasne(sezonaId);
    const klubId = this.auth.klubId();
    if (klubId) this.ucitajMojeTakmicara(klubId);
  }

  private ucitajEkipe(): void {
    this.ekipaService.uzmiZaTurnir(this.turnir().id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: e => { this.ekipe = e; this.cdr.markForCheck(); },
        error: () => {}
      });
  }

  private ucitajUzrasne(sezonaId: number): void {
    this.sezonaService.uzmiKonfiguraciju(sezonaId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: k => { this.uzrasneKategorije = k.uzrasneKategorije; this.cdr.markForCheck(); },
        error: () => {}
      });
  }

  private ucitajMojeTakmicara(klubId: number): void {
    this.takmicarService.uzmiTakmicareZaKlub(klubId)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: t => { this.mojeTakmicari = t; this.cdr.markForCheck(); },
        error: () => {}
      });
  }

  mojeEkipe(): IEkipa[] {
    const klubId = this.auth.klubId();
    if (this.auth.jeAdmin()) return this.ekipe;
    return this.ekipe.filter(e => e.klubId === klubId);
  }

  pokreniEkipaForm(tip: 'kata' | 'kumite'): void { this.prikaziEkipaForm = tip; }
  otkaziEkipaForm(): void { this.prikaziEkipaForm = null; }

  snimiEkipu(dto: IEkipaKreiranje): void {
    if (!this.prikaziEkipaForm) return;
    const tip = this.prikaziEkipaForm;
    this.snimanjeEkipe = true;
    const obs = tip === 'kata'
      ? this.ekipaService.kreirajKata(this.turnir().id, dto)
      : this.ekipaService.kreirajKumite(this.turnir().id, dto);
    obs.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => {
        this.snimanjeEkipe = false;
        this.prikaziEkipaForm = null;
        this.toast.show(`${tip === 'kata' ? 'Kata' : 'Kumite'} ekipa je registrovana.`, 'success');
        this.ucitajEkipe();
      },
      error: err => {
        this.snimanjeEkipe = false;
        this.toast.show(this.greskaServis.izvuciPoruku(err, 'Greška pri registraciji ekipe.'), 'error');
        this.cdr.markForCheck();
      }
    });
  }

  obrisiEkipu(id: number): void {
    if (!confirm('Ukloniti ovu ekipu?')) return;
    this.ekipaService.obrisi(id)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => { this.toast.show('Ekipa uklonjena.', 'info'); this.ucitajEkipe(); },
        error: () => this.toast.show('Greška pri brisanju ekipe.', 'error')
      });
  }
}
