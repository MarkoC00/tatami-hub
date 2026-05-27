import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { TakmicarService } from '../../../../core/services/takmicar.service';
import { Takmicar } from '../../../../core/models/takmicar.model';

@Component({
  selector: 'app-takmicari-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    ButtonComponent,
    LoadingComponent
  ],
  templateUrl: './takmicari-list.component.html',
  styleUrl: './takmicari-list.component.css'
})
export class TakmicariListComponent implements OnInit {
  takmicari: Takmicar[] = [];
  filteredTakmicari: Takmicar[] = [];
  loading = false;
  searchTerm = '';

  constructor(private takmicarService: TakmicarService) { }

  ngOnInit(): void {
    this.loadTakmicari();
  }

  loadTakmicari(): void {
    this.loading = true;
    this.takmicarService.getAllTakmicari().subscribe({
      next: (takmicari) => {
        this.takmicari = takmicari;
        this.applyFilters();
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading competitors:', err);
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    this.filteredTakmicari = this.takmicari.filter(t =>
      t.ime.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
      t.prezime.toLowerCase().includes(this.searchTerm.toLowerCase())
    );
  }

  onSearchChange(searchTerm: string): void {
    this.searchTerm = searchTerm;
    this.applyFilters();
  }
}
