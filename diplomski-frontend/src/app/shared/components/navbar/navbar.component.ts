import { Component, DestroyRef, inject, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { NavigationEnd, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { filter } from 'rxjs/operators';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.css',
})
export class NavbarComponent {
  private destroyRef = inject(DestroyRef);
  private cdr = inject(ChangeDetectorRef);
  menuOtvoren = false;

  constructor(
    public auth: AuthService,
    private router: Router,
  ) {
    this.router.events
      .pipe(
        filter((e) => e instanceof NavigationEnd),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(() => { this.zatvoriMeni(); this.cdr.markForCheck(); });
  }

  preklopiMeni(): void {
    this.menuOtvoren = !this.menuOtvoren;
  }

  zatvoriMeni(): void {
    this.menuOtvoren = false;
  }

  odjavi(): void {
    this.auth.odjavi();
    this.zatvoriMeni();
  }
}
