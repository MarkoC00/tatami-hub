import { Component, input, ChangeDetectionStrategy } from '@angular/core';

@Component({
  selector: 'app-skeleton',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [],
  template: `
    @switch (varijanta()) {
      @case ('kartica') {
        <div class="skeleton-kartica">
          <div class="skeleton-linija sk-w70"></div>
          <div class="skeleton-linija sk-w40"></div>
          <div class="skeleton-linija sk-w55"></div>
          <div class="skeleton-linija sk-w30"></div>
        </div>
      }
      @case ('lista') {
        <div class="skeleton-lista">
          @for (_ of redovi(); track $index) {
            <div class="skeleton-red">
              <div class="skeleton-linija sk-w80"></div>
              <div class="skeleton-linija sk-w40"></div>
            </div>
          }
        </div>
      }
      @default {
        <div class="skeleton-linija sk-w100"></div>
      }
    }
  `,
  styles: [`
    .skeleton-kartica { padding: 1.5rem; background: var(--bg-secondary); border-radius: 8px; border: 1px solid rgba(255,255,255,0.07); }
    .skeleton-lista { display: flex; flex-direction: column; gap: 0.75rem; }
    .skeleton-red { background: var(--bg-secondary); padding: 1rem 1.25rem; border-radius: 8px; display: flex; flex-direction: column; gap: 0.5rem; }
    .skeleton-linija {
      height: 14px;
      background: linear-gradient(90deg, var(--bg-tertiary, #2a2a2a) 25%, rgba(255,255,255,0.05) 50%, var(--bg-tertiary, #2a2a2a) 75%);
      background-size: 200% 100%;
      animation: skeleton-pulse 1.4s ease-in-out infinite;
      border-radius: 4px;
    }
    .sk-w30 { width: 30%; } .sk-w40 { width: 40%; } .sk-w55 { width: 55%; }
    .sk-w70 { width: 70%; } .sk-w80 { width: 80%; } .sk-w100 { width: 100%; }
    @keyframes skeleton-pulse {
      0% { background-position: 200% 0; }
      100% { background-position: -200% 0; }
    }
  `],
})
export class SkeletonComponent {
  varijanta = input<'kartica' | 'lista' | 'linija'>('kartica');
  redovi = input<number[]>([1, 2, 3, 4, 5, 6]);
}
