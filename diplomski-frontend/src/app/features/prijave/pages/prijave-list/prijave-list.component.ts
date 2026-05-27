import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { LoadingComponent } from '../../../../shared/components/loading/loading.component';
import { CardComponent } from '../../../../shared/components/card/card.component';
import { AlertComponent } from '../../../../shared/components/alert/alert.component';

@Component({
  selector: 'app-prijave-list',
  standalone: true,
  imports: [CommonModule, LoadingComponent, CardComponent, AlertComponent],
  template: `
    <div class="prijave-list">
      <div class="page-header">
        <h1>Prijave</h1>
        <p class="page-subtitle">Pregled svih prijava na turnire</p>
      </div>

      <div class="container mt-xl">
        <app-alert type="info">
          Ova sekcija je u razvoju. Uskoro će biti dostupan pregled svih prijava.
        </app-alert>

        <div style="text-align: center; padding: var(--spacing-xxl); color: var(--text-disabled);">
          <p>Funkcionalnost za upravljanje prijava biće dostupna u sledećoj verziji.</p>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .prijave-list {
      width: 100%;
    }

    .page-header {
      background: linear-gradient(135deg, var(--bg-secondary) 0%, var(--primary-red-dark) 100%);
      padding: var(--spacing-xl) var(--spacing-lg);
      margin-bottom: var(--spacing-xl);
      border-bottom: 2px solid var(--primary-red);
      text-align: center;
    }

    .page-header h1 {
      font-size: var(--font-size-h1);
      margin: 0 0 var(--spacing-md) 0;
      color: var(--text-primary);
    }

    .page-subtitle {
      font-size: var(--font-size-lg);
      color: var(--text-secondary);
      margin: 0;
    }
  `]
})
export class PrijaveListComponent implements OnInit {

  constructor() { }

  ngOnInit(): void {
  }

}
