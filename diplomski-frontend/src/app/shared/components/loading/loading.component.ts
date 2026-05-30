import { Component, input, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-loading',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    <div [class]="getLoadingClasses()">
      <div class="spinner"></div>
      @if (message()) {
        <p class="loading-message">{{ message() }}</p>
      }
    </div>
  `,
  styles: [
    `
      .loading-container {
        display: flex;
        flex-direction: column;
        align-items: center;
        justify-content: center;
        gap: var(--spacing-md);
        padding: var(--spacing-xxl);
        text-align: center;
      }

      .loading-container.inline {
        min-height: 200px;
      }

      .loading-container.fullscreen {
        position: fixed;
        top: 0;
        left: 0;
        right: 0;
        bottom: 0;
        background-color: rgba(26, 26, 26, 0.8);
        z-index: 999;
      }

      .spinner {
        width: 48px;
        height: 48px;
        border: 4px solid rgba(196, 30, 58, 0.2);
        border-top: 4px solid var(--primary-red);
        border-radius: 50%;
        animation: spin 1s linear infinite;
      }

      @keyframes spin {
        to {
          transform: rotate(360deg);
        }
      }

      .loading-message {
        color: var(--text-secondary);
        font-size: var(--font-size-base);
        margin: 0;
      }
    `,
  ],
})
export class LoadingComponent {
  message = input<string>();
  fullscreen = input(false);

  getLoadingClasses(): string {
    const classes = ['loading-container'];
    if (this.fullscreen()) classes.push('fullscreen');
    else classes.push('inline');
    return classes.join(' ');
  }
}
