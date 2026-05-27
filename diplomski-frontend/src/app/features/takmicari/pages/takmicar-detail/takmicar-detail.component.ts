import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';
import { TakmicarService } from '../../../../core/services/takmicar.service';
import { KlubService } from '../../../../core/services/klub.service';
import { Takmicar } from '../../../../core/models/takmicar.model';
import { Klub } from '../../../../core/models/klub.model';

@Component({
  selector: 'app-takmicar-detail',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    ButtonComponent,
    LoadingComponent,
    AlertComponent
  ],
  templateUrl: './takmicar-detail.component.html',
  styleUrl: './takmicar-detail.component.css'
})
export class TakmicarDetailComponent implements OnInit {
  takmicar: Takmicar | null = null;
  klub: Klub | null = null;
  loading = false;
  error = false;

  constructor(
    private route: ActivatedRoute,
    private takmicarService: TakmicarService,
    private klubService: KlubService
  ) { }

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      if (params['id']) {
        this.loadTakmicar(parseInt(params['id']));
      }
    });
  }

  loadTakmicar(id: number): void {
    this.loading = true;
    this.takmicarService.getTakmicarById(id).subscribe({
      next: (takmicar) => {
        this.takmicar = takmicar;
        this.loadKlub(takmicar.klubId);
      },
      error: (err) => {
        console.error('Error loading competitor:', err);
        this.error = true;
        this.loading = false;
      }
    });
  }

  loadKlub(klubId: number): void {
    this.klubService.getKlubById(klubId).subscribe({
      next: (klub) => {
        this.klub = klub;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading club:', err);
        this.loading = false;
      }
    });
  }

  getAge(): number {
    const today = new Date();
    const birthDate = new Date(this.takmicar?.datumRodjenja || '');
    let age = today.getFullYear() - birthDate.getFullYear();
    const monthDiff = today.getMonth() - birthDate.getMonth();
    if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birthDate.getDate())) {
      age--;
    }
    return age;
  }
}
