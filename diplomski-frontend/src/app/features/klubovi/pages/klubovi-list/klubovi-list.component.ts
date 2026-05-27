import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { ButtonComponent } from '../../../../shared/components/button/button.component';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { KlubService } from '../../../../core/services/klub.service';
import { Klub } from '../../../../core/models/klub.model';

@Component({
  selector: 'app-klubowi-list',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    CardComponent,
    ButtonComponent,
    LoadingComponent
  ],
  templateUrl: './klubovi-list.component.html',
  styleUrl: './klubovi-list.component.css'
})
export class KlubowiListComponent implements OnInit {
  klubovi: Klub[] = [];
  filteredKlubovi: Klub[] = [];
  loading = false;
  searchTerm = '';

  constructor(private klubService: KlubService) { }

  ngOnInit(): void {
    this.loadKlubovi();
  }

  loadKlubovi(): void {
    this.loading = true;
    this.klubService.getAllKlubovi().subscribe({
      next: (klubovi) => {
        this.klubovi = klubovi;
        this.applyFilters();
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading clubs:', err);
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    this.filteredKlubovi = this.klubovi.filter(k =>
      k.naziv.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
      k.grad.toLowerCase().includes(this.searchTerm.toLowerCase())
    );
  }

  onSearchChange(searchTerm: string): void {
    this.searchTerm = searchTerm;
    this.applyFilters();
  }
}
