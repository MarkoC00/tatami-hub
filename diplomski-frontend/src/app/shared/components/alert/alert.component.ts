import { Component, input, ChangeDetectionStrategy } from '@angular/core';

export type AlertType = 'success' | 'error' | 'warning' | 'info';

@Component({
  selector: 'app-alert',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    <div [class]="getAlertClasses()">
      <span class="alert-icon">{{ getIcon() }}</span>
      <div class="alert-content">
        <ng-content></ng-content>
      </div>
    </div>
  `,
  styles: [
    `
      .alert {
        padding: var(--spacing-md) var(--spacing-lg);
        border-radius: var(--border-radius-md);
        display: flex;
        gap: var(--spacing-md);
        align-items: flex-start;
        border-left: 4px solid;
        margin-bottom: var(--spacing-md);
      }

      .alert-success {
        background-color: rgba(76, 175, 80, 0.1);
        border-left-color: var(--success);
        color: var(--success);
      }

      .alert-error {
        background-color: rgba(244, 67, 54, 0.1);
        border-left-color: var(--error);
        color: var(--error);
      }

      .alert-warning {
        background-color: rgba(255, 152, 0, 0.1);
        border-left-color: var(--warning);
        color: var(--warning);
      }

      .alert-info {
        background-color: rgba(33, 150, 243, 0.1);
        border-left-color: var(--info);
        color: var(--info);
      }

      .alert-icon {
        font-weight: bold;
        font-size: var(--font-size-lg);
        flex-shrink: 0;
      }

      .alert-content {
        flex: 1;
        font-size: var(--font-size-sm);
      }
    `,
  ],
})
export class AlertComponent {
  type = input<AlertType>('info');

  getAlertClasses(): string {
    return `alert alert-${this.type()}`;
  }

  getIcon(): string {
    const icons: { [key in AlertType]: string } = {
      success: '✓',
      error: '✕',
      warning: '⚠',
      info: 'ⓘ',
    };
    return icons[this.type()];
  }
}
