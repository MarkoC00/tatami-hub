import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { ToastService } from '../../../../core/services/toast.service';
import { Turnir } from '../../../../core/models/turnir.model';

@Component({
  selector: 'app-turniri-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    LoadingComponent
  ],
  templateUrl: './turniri-list.component.html',
  styleUrl: './turniri-list.component.css'
})
export class TurniriListComponent implements OnInit {
  turniri: Turnir[] = [];
  filteredTurniri: Turnir[] = [];
  loading = false;
  searchTerm = '';
  filterType = '';

  constructor(private turnirService: TurnirService, private toast: ToastService) { }

  ngOnInit(): void {
    this.loadTurniri();
  }

  loadTurniri(): void {
    this.loading = true;
    this.turnirService.getAllTurniri().subscribe({
      next: (turniri) => {
        this.turniri = turniri;
        this.applyFilters();
        this.loading = false;
      },
      error: () => {
        this.loading = false;
        this.toast.show('Greška pri učitavanju turnira.', 'error');
      }
    });
  }

  applyFilters(): void {
    this.filteredTurniri = this.turniri.filter(t => {
      const matchesSearch = t.naziv.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
                           t.grad.toLowerCase().includes(this.searchTerm.toLowerCase());
      const matchesType = !this.filterType || t.tipPrijave === this.filterType;
      return matchesSearch && matchesType;
    });
  }

  onSearchChange(searchTerm: string): void {
    this.searchTerm = searchTerm;
    this.applyFilters();
  }

  onFilterChange(filterType: string): void {
    this.filterType = filterType;
    this.applyFilters();
  }

  getTournamentStatus(turnir: Turnir): string {
    const now = new Date();
    const regEnd = new Date(turnir.datumZavrsetkaPrijave);
    const tournamentDate = new Date(turnir.datumOdrzavanja);

    if (now > regEnd && now < tournamentDate) return 'Prijave zatvorene';
    if (now > tournamentDate) return 'Završen';
    return 'Aktivna prijava';
  }
}
