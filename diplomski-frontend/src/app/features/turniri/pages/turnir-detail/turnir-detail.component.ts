import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { TakmicarService } from '../../../../core/services/takmicar.service';
import { AuthService } from '../../../../core/services/auth.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Turnir, StatusTurnira, TipPrijave } from '../../../../core/models/turnir.model';
import { Takmicar } from '../../../../core/models/takmicar.model';

@Component({
  selector: 'app-turnir-detail',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RouterLink,
    CardComponent,
    LoadingComponent,
    AlertComponent
  ],
  templateUrl: './turnir-detail.component.html',
  styleUrl: './turnir-detail.component.css'
})
export class TurnirDetailComponent implements OnInit {
  turnir: Turnir | null = null;
  drawData: any[] = [];
  loading = false;
  drawLoading = false;
  error = false;
  showDraw = false;
  drawError = '';
  StatusTurnira = StatusTurnira;

  // Participants overview
  ucesnici: any = null;

  // Enrollment
  mojeTakmicari: Takmicar[] = [];
  prijave: any[] = [];
  selectedTakmicarId: number | null = null;
  selectedTipPrijave: TipPrijave = TipPrijave.PojedinacneKate;
  enrolling = false;
  enrollError = '';
  tipPrijaveOptions = [
    { value: TipPrijave.PojedinacneKate, label: 'Pojedinačne Kate' },
    { value: TipPrijave.PojedinacneBorbe, label: 'Pojedinačne Borbe' },
    { value: TipPrijave.EkipnoKate, label: 'Ekipno Kate' },
    { value: TipPrijave.EkipnoBorbe, label: 'Ekipno Borbe' }
  ];

  constructor(
    private route: ActivatedRoute,
    private turnirService: TurnirService,
    private takmicarService: TakmicarService,
    public auth: AuthService,
    private toast: ToastService
  ) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.loadTurnir(parseInt(params['id']));
      }
    });
  }

  loadTurnir(id: number): void {
    this.loading = true;
    this.turnirService.getTurnirById(id).subscribe({
      next: (turnir) => {
        this.turnir = turnir;
        this.loading = false;
        this.loadPrijave(id);
        this.loadUcesnici(id);
        if (this.auth.isKlub() && turnir.status === StatusTurnira.Aktivan) {
          this.loadMojeTakmicari();
        }
      },
      error: () => {
        this.error = true;
        this.loading = false;
      }
    });
  }

  loadMojeTakmicari(): void {
    const id = this.auth.klubId();
    if (!id) return;
    this.takmicarService.getTakmicarByKlubId(id).subscribe({
      next: t => this.mojeTakmicari = t,
      error: () => this.toast.show('Greška pri učitavanju takmičara.', 'error')
    });
  }

  loadUcesnici(turnirId: number): void {
    this.turnirService.getUcesnici(turnirId).subscribe({
      next: data => this.ucesnici = data,
      error: () => {}
    });
  }

  loadPrijave(turnirId: number): void {
    this.turnirService.getPrijaveZaTurnir(turnirId).subscribe({
      next: p => this.prijave = p,
      error: () => this.toast.show('Greška pri učitavanju prijava.', 'error')
    });
  }

  enroll(): void {
    if (!this.turnir || !this.selectedTakmicarId) return;
    this.enrolling = true;
    this.enrollError = '';
    this.turnirService.prijaviTakmicara(this.turnir.id, this.selectedTakmicarId, this.selectedTipPrijave).subscribe({
      next: () => {
        this.enrolling = false;
        this.selectedTakmicarId = null;
        this.toast.show('Takmičar je uspešno prijavljen!', 'success');
        this.loadPrijave(this.turnir!.id);
      },
      error: (err) => {
        this.enrolling = false;
        this.enrollError = err?.error ?? 'Greška pri prijavi. Možda je takmičar već prijavljen.';
      }
    });
  }

  takmicarVecPrijavljen(id: number): boolean {
    return this.prijave.some(p => p.takmicarId === id);
  }

  loadDraw(): void {
    if (!this.turnir) return;
    this.drawLoading = true;
    this.drawError = '';
    this.showDraw = false;
    this.turnirService.getTournamentDraw(this.turnir.id).subscribe({
      next: (data) => {
        this.drawData = data?.kategorije ?? [];
        this.showDraw = true;
        this.drawLoading = false;
      },
      error: (err) => {
        this.drawLoading = false;
        if (err.status === 404) {
          this.drawError = 'Izvlačenje još nije napravljeno za ovaj turnir.';
        } else {
          this.toast.show('Greška pri učitavanju izvlačenja.', 'error');
        }
      }
    });
  }

  getDaysUntilTournament(): number {
    if (!this.turnir) return 0;
    const now = new Date();
    const tournament = new Date(this.turnir.datumOdrzavanja);
    const diff = tournament.getTime() - now.getTime();
    return Math.ceil(diff / (1000 * 3600 * 24));
  }
}
