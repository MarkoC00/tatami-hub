import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { Turnir } from '../../../../core/models/turnir.model';

@Component({
  selector: 'app-turnir-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    ButtonComponent,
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
  error = false;
  showDraw = false;

  constructor(
    private route: ActivatedRoute,
    private turnirService: TurnirService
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
      },
      error: (err) => {
        console.error('Error loading tournament:', err);
        this.error = true;
        this.loading = false;
      }
    });
  }

  loadDraw(): void {
    if (!this.turnir) return;
    this.loading = true;
    this.turnirService.getTournamentDraw(this.turnir.id).subscribe({
      next: (data) => {
        this.drawData = Array.isArray(data) ? data : [data];
        this.showDraw = true;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading draw:', err);
        this.loading = false;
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
