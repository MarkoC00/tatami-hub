import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../core/services/api.service';
import { ToastService } from '../../../core/services/toast.service';
import { Turnir } from '../../../core/models/turnir.model';
import { TurnirService } from '../../../core/services/turnir.service';

interface IOrganizator { id: number; korisnikIme: string; }
interface ITurnirOrganizator { korisnikId: number; korisnikIme: string; }

@Component({
  selector: 'app-organizatori-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <section class="organizatori-admin">
      <div class="section-header">
        <h2 class="section-title">Organizatori</h2>
      </div>

      <div class="inline-form">
        <input type="text" [(ngModel)]="noviOrg.korisnikIme" placeholder="Korisničko ime" />
        <input type="password" [(ngModel)]="noviOrg.lozinka" placeholder="Lozinka" />
        <button class="btn btn-primary btn-sm" (click)="kreiraj()" [disabled]="cuvanje">Kreiraj organizatora</button>
      </div>

      <table class="org-tabela" *ngIf="organizatori.length > 0">
        <thead><tr><th>Korisničko ime</th><th>Dodeljeni turniri</th><th>Dodeli turnir</th></tr></thead>
        <tbody>
          <tr *ngFor="let o of organizatori">
            <td>{{ o.korisnikIme }}</td>
            <td>
              <span *ngFor="let v of vezeZaOrg(o.id)" class="badge">
                {{ v.naziv }}
                <button class="link-danger" (click)="ukloni(v.turnirId, o.id)">×</button>
              </span>
              <span *ngIf="vezeZaOrg(o.id).length === 0" class="empty">—</span>
            </td>
            <td>
              <select [(ngModel)]="izabraniTurnir[o.id]">
                <option [ngValue]="null" disabled>— turnir —</option>
                <option *ngFor="let t of turniri" [ngValue]="t.id">{{ t.naziv }}</option>
              </select>
              <button class="btn btn-sm" (click)="dodeli(o.id)" [disabled]="!izabraniTurnir[o.id]">Dodeli</button>
            </td>
          </tr>
        </tbody>
      </table>
      <div *ngIf="organizatori.length === 0" class="empty-state">Nema kreiranih organizatora.</div>
    </section>
  `,
  styles: [`
    .organizatori-admin { display: flex; flex-direction: column; gap: 1rem; padding: 1rem 0; }
    .inline-form { display: flex; gap: 0.5rem; flex-wrap: wrap; }
    .inline-form input { padding: 0.4rem 0.6rem; }
    .org-tabela { width: 100%; border-collapse: collapse; }
    .org-tabela th, .org-tabela td { padding: 0.5rem; text-align: left; border-bottom: 1px solid rgba(255,255,255,0.1); }
    .badge { display: inline-flex; align-items: center; gap: 4px; padding: 2px 8px; margin: 2px;
      background: rgba(33,150,243,0.15); color: #64b5f6; border: 1px solid rgba(33,150,243,0.3); border-radius: 99px; font-size: 0.75rem; }
    .link-danger { background: none; border: none; color: #ef9a9a; cursor: pointer; font-weight: 700; }
    .empty { color: var(--text-disabled); font-style: italic; }
    .empty-state { text-align: center; padding: 1.5rem; color: var(--text-disabled); font-style: italic; }
  `]
})
export class OrganizatoriAdminComponent implements OnInit {
  organizatori: IOrganizator[] = [];
  turniri: Turnir[] = [];
  veze: Record<number, ITurnirOrganizator[]> = {};
  noviOrg = { korisnikIme: '', lozinka: '' };
  cuvanje = false;
  izabraniTurnir: Record<number, number | null> = {};

  constructor(private api: ApiService, private turnirSvc: TurnirService, private toast: ToastService) {}

  ngOnInit(): void {
    this.ucitajOrganizatore();
    this.turnirSvc.uzmiSveTurnire().subscribe({ next: t => this.turniri = t });
  }

  ucitajOrganizatore(): void {
    this.api.get<IOrganizator[]>('/admin/organizatori').subscribe({
      next: lista => {
        this.organizatori = lista;
        lista.forEach(o => this.ucitajVeze(o.id));
      }
    });
  }

  ucitajVeze(organizatorId: number): void {
    this.turniri.forEach(t => {
      this.api.get<ITurnirOrganizator[]>(`/admin/turniri/${t.id}/organizatori`).subscribe({
        next: lista => {
          lista.filter(v => v.korisnikId === organizatorId).forEach(v => {
            if (!this.veze[organizatorId]) this.veze[organizatorId] = [];
            if (!this.veze[organizatorId].some(x => x.korisnikId === v.korisnikId)) {
              this.veze[organizatorId].push({ ...v, ...({ turnirId: t.id, naziv: t.naziv } as any) });
            }
          });
        }
      });
    });
  }

  vezeZaOrg(id: number): any[] { return this.veze[id] ?? []; }

  kreiraj(): void {
    if (!this.noviOrg.korisnikIme.trim() || !this.noviOrg.lozinka) return;
    this.cuvanje = true;
    this.api.post('/admin/organizatori', this.noviOrg).subscribe({
      next: () => {
        this.toast.show('Organizator kreiran.', 'success');
        this.noviOrg = { korisnikIme: '', lozinka: '' };
        this.cuvanje = false;
        this.veze = {};
        this.ucitajOrganizatore();
      },
      error: e => { this.cuvanje = false; this.toast.show(e?.error ?? 'Greška pri kreiranju.', 'error'); }
    });
  }

  dodeli(organizatorId: number): void {
    const turnirId = this.izabraniTurnir[organizatorId];
    if (!turnirId) return;
    this.api.post(`/admin/turniri/${turnirId}/organizatori/${organizatorId}`, {}).subscribe({
      next: () => {
        this.toast.show('Dodeljen.', 'success');
        this.izabraniTurnir[organizatorId] = null;
        this.veze = {};
        this.ucitajOrganizatore();
      },
      error: e => this.toast.show(e?.error ?? 'Greška pri dodeli.', 'error')
    });
  }

  ukloni(turnirId: number, organizatorId: number): void {
    this.api.delete(`/admin/turniri/${turnirId}/organizatori/${organizatorId}`).subscribe({
      next: () => {
        this.toast.show('Uklonjen.', 'info');
        this.veze = {};
        this.ucitajOrganizatore();
      }
    });
  }
}
