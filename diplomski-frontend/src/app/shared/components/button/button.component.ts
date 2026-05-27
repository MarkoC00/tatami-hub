import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

export type ButtonVariant = 'primary' | 'secondary' | 'danger' | 'success' | 'warning';
export type ButtonSize = 'sm' | 'md' | 'lg';

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  template: `
    <button
      [type]="type"
      [disabled]="disabled || loading"
      [class]="getButtonClasses()"
      (click)="onClick()"
    >
      <span *ngIf="loading" class="spinner"></span>
      {{ label }}
    </button>
  `,
  styles: [`
    button {
      display: inline-flex;
      align-items: center;
      justify-content: center;
      gap: var(--spacing-sm);
      padding: var(--spacing-sm) var(--spacing-md);
      font-size: var(--font-size-base);
      font-weight: 600;
      border: none;
      border-radius: var(--border-radius-md);
      cursor: pointer;
      transition: all var(--transition-normal);
      text-decoration: none;
      white-space: nowrap;
      user-select: none;
    }

    button:disabled {
      cursor: not-allowed;
      opacity: 0.5;
    }

    button:focus {
      outline: 2px solid var(--primary-red);
      outline-offset: 2px;
    }

    /* Primary Button */
    .btn-primary {
      background-color: var(--primary-red);
      color: white;
      border: 2px solid var(--primary-red);
    }

    .btn-primary:hover:not(:disabled) {
      background-color: var(--primary-red-light);
      border-color: var(--primary-red-light);
      box-shadow: var(--shadow-hover);
    }

    /* Secondary Button */
    .btn-secondary {
      background-color: var(--bg-secondary);
      color: var(--text-primary);
      border: 2px solid var(--primary-red);
    }

    .btn-secondary:hover:not(:disabled) {
      background-color: var(--primary-red);
      color: white;
      box-shadow: var(--shadow-hover);
    }

    /* Danger Button */
    .btn-danger {
      background-color: #d32f2f;
      color: white;
      border: 2px solid #d32f2f;
    }

    .btn-danger:hover:not(:disabled) {
      background-color: #f44336;
      border-color: #f44336;
      box-shadow: var(--shadow-hover);
    }

    /* Success Button */
    .btn-success {
      background-color: var(--success);
      color: white;
      border: 2px solid var(--success);
    }

    .btn-success:hover:not(:disabled) {
      background-color: #45a049;
      border-color: #45a049;
      box-shadow: var(--shadow-hover);
    }

    /* Warning Button */
    .btn-warning {
      background-color: var(--warning);
      color: white;
      border: 2px solid var(--warning);
    }

    .btn-warning:hover:not(:disabled) {
      background-color: #fb8c00;
      border-color: #fb8c00;
      box-shadow: var(--shadow-hover);
    }

    /* Size Variants */
    .btn-sm {
      padding: var(--spacing-xs) var(--spacing-sm);
      font-size: var(--font-size-sm);
    }

    .btn-md {
      padding: var(--spacing-sm) var(--spacing-md);
      font-size: var(--font-size-base);
    }

    .btn-lg {
      padding: var(--spacing-md) var(--spacing-lg);
      font-size: var(--font-size-lg);
    }

    /* Loading Spinner */
    .spinner {
      display: inline-block;
      width: 16px;
      height: 16px;
      border: 2px solid rgba(255, 255, 255, 0.3);
      border-radius: 50%;
      border-top-color: white;
      animation: spin 0.8s linear infinite;
    }

    @keyframes spin {
      to { transform: rotate(360deg); }
    }
  `]
})
export class ButtonComponent {
  @Input() label: string = 'Button';
  @Input() type: 'button' | 'submit' | 'reset' = 'button';
  @Input() variant: ButtonVariant = 'primary';
  @Input() size: ButtonSize = 'md';
  @Input() disabled: boolean = false;
  @Input() loading: boolean = false;
  @Output() clicked = new EventEmitter<void>();

  getButtonClasses(): string {
    const classes = ['btn', `btn-${this.variant}`, `btn-${this.size}`];
    return classes.join(' ');
  }

  onClick(): void {
    if (!this.disabled && !this.loading) {
      this.clicked.emit();
    }
  }
}
