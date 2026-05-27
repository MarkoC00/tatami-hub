import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-card',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div [class]="getCardClasses()">
      <div *ngIf="title" class="card-header">
        <h3 class="card-title">{{ title }}</h3>
      </div>
      <div class="card-body">
        <ng-content></ng-content>
      </div>
      <div *ngIf="footer" class="card-footer">
        <ng-content select="[card-footer]"></ng-content>
      </div>
    </div>
  `,
  styles: [`
    .card {
      background-color: var(--bg-secondary);
      border: 1px solid var(--border-color);
      border-radius: var(--border-radius-lg);
      overflow: hidden;
      transition: all var(--transition-normal);
      display: flex;
      flex-direction: column;
      height: 100%;
    }

    .card:hover {
      border-color: var(--primary-red);
      box-shadow: var(--shadow-hover);
    }

    .card-header {
      padding: var(--spacing-lg) var(--spacing-lg);
      border-bottom: 1px solid var(--border-color);
      background-color: var(--bg-tertiary);
    }

    .card-title {
      margin: 0;
      font-size: var(--font-size-lg);
      color: var(--text-primary);
      font-weight: 600;
    }

    .card-body {
      padding: var(--spacing-lg);
      flex: 1;
    }

    .card-footer {
      padding: var(--spacing-lg);
      border-top: 1px solid var(--border-color);
      background-color: var(--bg-tertiary);
    }

    .card.no-padding .card-body {
      padding: 0;
    }

    .card.no-hover:hover {
      border-color: var(--border-color);
      box-shadow: none;
    }
  `]
})
export class CardComponent {
  @Input() title?: string;
  @Input() footer: boolean = false;
  @Input() noPadding: boolean = false;
  @Input() noHover: boolean = false;

  getCardClasses(): string {
    const classes = ['card'];
    if (this.noPadding) classes.push('no-padding');
    if (this.noHover) classes.push('no-hover');
    return classes.join(' ');
  }
}
