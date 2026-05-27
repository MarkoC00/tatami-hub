import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TurnirService } from '../../core/services/turnir.service';
import { KlubService } from '../../core/services/klub.service';
import { ToastService } from '../../core/services/toast.service';
import { LoadingComponent } from '../../shared/components/loading/loading.component';
import { AlertComponent } from '../../shared/components/alert/alert.component';
import { Turnir, StatusTurnira } from '../../core/models/turnir.model';
import { Klub } from '../../core/models/klub.model';

type Tab = 'zahtevi' | 'turniri' | 'klubovi';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, LoadingComponent, AlertComponent],
  templateUrl: './admin.component.html',
  styleUrl: './admin.component.css'
})
export class AdminComponent implements OnInit {
  activeTab: Tab = 'zahtevi';
  StatusTurnira = StatusTurnira;

  // ── Zahtevi tab ─────────────────────────────────────────────────
  zahtevi: Turnir[] = [];
  zaheviLoading = false;
  zahteviError = '';
  confirming: { id: number; action: 'odobri' | 'odbij' } | null = null;
  actionInProgress = false;

  // ── Turniri tab ─────────────────────────────────────────────────
  aktivniTurniri: Turnir[] = [];
  turniriLoading = false;
  turniriError = '';
  drawActionId: number | null = null;
  confirmDraw: { id: number; naziv: string; action: 'generate' | 'delete' } | null = null;
  drawActionInProgress = false;

  // draw status per tournament: string = date generated, null = no draw, missing key = loading
  drawMap: Record<number, string | null> = {};
  drawStatusesLoading = false;

  // ── Klubovi tab ──────────────────────────────────────────────────
  klubovi: Klub[] = [];
  kluboviLoading = false;
  kluboviError = '';
  confirmDeleteKlub: { id: number; naziv: string } | null = null;
  deleteKlubInProgress = false;

  constructor(
    private turnirService: TurnirService,
    private klubService: KlubService,
    private toast: ToastService
  ) {}

  ngOnInit(): void {
    this.loadZahtevi();
    this.loadTurniri();
    this.loadKlubovi();
  }

  setTab(tab: Tab): void {
    this.activeTab = tab;
  }

  // ── Zahtevi ─────────────────────────────────────────────────────
  loadZahtevi(): void {
    this.zaheviLoading = true;
    this.zahteviError = '';
    this.turnirService.getZahtevi().subscribe({
      next: zahtevi => { this.zahtevi = zahtevi; this.zaheviLoading = false; },
      error: () => { this.zahteviError = 'Greška pri učitavanju zahteva.'; this.zaheviLoading = false; }
    });
  }

  get nacekanju(): Turnir[] {
    return this.zahtevi.filter(z => z.status === StatusTurnira.NaCekanju);
  }

  get odbijeni(): Turnir[] {
    return this.zahtevi.filter(z => z.status === StatusTurnira.Odbijen);
  }

  startConfirm(id: number, action: 'odobri' | 'odbij'): void {
    this.confirming = { id, action };
  }

  cancelConfirm(): void {
    this.confirming = null;
  }

  executeAction(): void {
    if (!this.confirming) return;
    const { id, action } = this.confirming;
    this.actionInProgress = true;

    const call = action === 'odobri'
      ? this.turnirService.odobriTurnir(id)
      : this.turnirService.odbijTurnir(id);

    call.subscribe({
      next: () => {
        this.actionInProgress = false;
        this.confirming = null;
        this.toast.show(action === 'odobri' ? 'Turnir je odobren.' : 'Turnir je odbijen.', 'success');
        this.loadZahtevi();
        this.drawMap = {};
        this.turnirService.loadAllTurniri();
      },
      error: () => {
        this.actionInProgress = false;
        this.confirming = null;
        this.toast.show('Greška pri izvršavanju akcije.', 'error');
      }
    });
  }

  // ── Turniri (draw management) ────────────────────────────────────
  loadTurniri(): void {
    this.turniriLoading = true;
    this.turniriError = '';
    this.turnirService.getAllTurniri().subscribe({
      next: turniri => {
        this.aktivniTurniri = turniri.filter(t => t.status === StatusTurnira.Aktivan);
        this.turniriLoading = false;
        this.loadDrawStatuses();
      },
      error: () => { this.turniriError = 'Greška pri učitavanju turnira.'; this.turniriLoading = false; }
    });
  }

  loadDrawStatuses(): void {
    const unchecked = this.aktivniTurniri.filter(t => !(t.id in this.drawMap));
    if (unchecked.length === 0) return;
    this.drawStatusesLoading = true;
    let pending = unchecked.length;
    const done = () => { if (--pending === 0) this.drawStatusesLoading = false; };

    unchecked.forEach(t => {
      this.turnirService.getTournamentDraw(t.id).subscribe({
        next: data => { this.drawMap[t.id] = data?.napravljeno ?? null; done(); },
        error: () => { this.drawMap[t.id] = null; done(); }
      });
    });
  }

  hasDraw(id: number): boolean {
    return this.drawMap[id] != null;
  }

  drawDate(id: number): string | null {
    return this.drawMap[id] ?? null;
  }

  registrationEnded(t: Turnir): boolean {
    return new Date(t.datumZavrsetkaPrijave as string) < new Date();
  }

  canGenerate(t: Turnir): boolean {
    return !this.drawStatusesLoading && !this.hasDraw(t.id) && this.registrationEnded(t);
  }

  startDrawAction(turnir: Turnir, action: 'generate' | 'delete'): void {
    this.confirmDraw = { id: turnir.id, naziv: turnir.naziv, action };
  }

  cancelDrawAction(): void {
    this.confirmDraw = null;
  }

  executeDrawAction(): void {
    if (!this.confirmDraw) return;
    const { id, action } = this.confirmDraw;
    this.drawActionInProgress = true;

    const call = action === 'generate'
      ? this.turnirService.generateDraw(id)
      : this.turnirService.deleteDraw(id);

    call.subscribe({
      next: (data) => {
        this.drawActionInProgress = false;
        this.confirmDraw = null;
        if (action === 'generate') {
          this.drawMap[id] = data?.napravljeno ?? new Date().toISOString();
          this.toast.show('Izvlačenje je uspešno generisano.', 'success');
        } else {
          this.drawMap[id] = null;
          this.toast.show('Izvlačenje je obrisano.', 'success');
        }
      },
      error: (err) => {
        this.drawActionInProgress = false;
        this.confirmDraw = null;
        const msg = err?.error ?? (action === 'generate' ? 'Greška pri generisanju izvlačenja.' : 'Greška pri brisanju izvlačenja.');
        this.toast.show(msg, 'error');
      }
    });
  }

  // ── Klubovi ──────────────────────────────────────────────────────
  loadKlubovi(): void {
    this.kluboviLoading = true;
    this.kluboviError = '';
    this.klubService.getAllKlubovi().subscribe({
      next: klubovi => { this.klubovi = klubovi; this.kluboviLoading = false; },
      error: () => { this.kluboviError = 'Greška pri učitavanju klubova.'; this.kluboviLoading = false; }
    });
  }

  startDeleteKlub(klub: Klub): void {
    this.confirmDeleteKlub = { id: klub.id, naziv: klub.naziv };
  }

  cancelDeleteKlub(): void {
    this.confirmDeleteKlub = null;
  }

  executeDeleteKlub(): void {
    if (!this.confirmDeleteKlub) return;
    const { id } = this.confirmDeleteKlub;
    this.deleteKlubInProgress = true;

    this.klubService.deleteKlub(id).subscribe({
      next: () => {
        this.deleteKlubInProgress = false;
        this.confirmDeleteKlub = null;
        this.toast.show('Klub je obrisan.', 'info');
        this.loadKlubovi();
      },
      error: () => {
        this.deleteKlubInProgress = false;
        this.confirmDeleteKlub = null;
        this.toast.show('Greška pri brisanju kluba.', 'error');
      }
    });
  }
}
