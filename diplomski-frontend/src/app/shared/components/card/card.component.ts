import { Component, input, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-card',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    <div [class]="getCardClasses()">
      @if (title()) {
        <div class="card-header">
          <h3 class="card-title">{{ title() }}</h3>
        </div>
      }
      <div class="card-body">
        <ng-content></ng-content>
      </div>
      @if (footer()) {
        <div class="card-footer">
          <ng-content select="[card-footer]"></ng-content>
        </div>
      }
    </div>
  `,
  styles: [
    `
      .card {
        background: var(--bg-secondary);
        border: 1px solid rgba(255, 255, 255, 0.07);
        border-radius: var(--border-radius-lg);
        overflow: hidden;
        transition:
          transform var(--transition-normal),
          box-shadow var(--transition-normal),
          border-color var(--transition-normal);
        display: flex;
        flex-direction: column;
        height: 100%;
      }

      .card:hover {
        transform: translateY(-3px);
        border-color: rgba(196, 30, 58, 0.4);
        box-shadow: var(--shadow-hover);
      }

      .card-header {
        padding: var(--spacing-lg);
        border-bottom: 1px solid rgba(255, 255, 255, 0.06);
        background: rgba(255, 255, 255, 0.03);
      }

      .card-title {
        margin: 0;
        font-family: 'Poppins', sans-serif;
        font-size: var(--font-size-lg);
        color: var(--text-primary);
        font-weight: 600;
      }

      /* <app-card class="naslov-bez-sirenja">: naslov se prelama u više redova i ne širi
         karticu (širinu određuje sadržaj kartice). */
      :host(.naslov-bez-sirenja) .card-title {
        width: 0;
        min-width: 100%;
        overflow-wrap: anywhere;
      }

      .card-body {
        padding: var(--spacing-lg);
        flex: 1;
      }

      .card-footer {
        padding: var(--spacing-md) var(--spacing-lg);
        border-top: 1px solid rgba(255, 255, 255, 0.06);
        background: rgba(255, 255, 255, 0.02);
      }

      .card.no-padding .card-body {
        padding: 0;
      }

      .card.no-hover:hover {
        transform: none;
        border-color: rgba(255, 255, 255, 0.07);
        box-shadow: none;
      }
    `,
  ],
})
export class CardComponent {
  title = input<string>();
  footer = input(false);
  noPadding = input(false);
  noHover = input(false);

  getCardClasses(): string {
    const classes = ['card'];
    if (this.noPadding()) classes.push('no-padding');
    if (this.noHover()) classes.push('no-hover');
    return classes.join(' ');
  }
}
