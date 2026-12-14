import { Component, DestroyRef, inject, signal, ChangeDetectionStrategy } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { UnosLozinkeComponent } from '../../../shared/components/unos-lozinke/unos-lozinke.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, UnosLozinkeComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './login.component.html',
  styleUrl: './login.component.css',
})
export class LoginComponent {
  private destroyRef = inject(DestroyRef);
  forma: FormGroup;
  /** Signali: menjaju se posle odgovora servera, pa sami osvežavaju OnPush prikaz. */
  readonly greska = signal<string | null>(null);
  readonly ucitava = signal(false);

  constructor(
    private fb: FormBuilder,
    private auth: AuthService,
    private router: Router,
  ) {
    this.forma = this.fb.group({
      korisnikIme: ['', [Validators.required]],
      lozinka: ['', [Validators.required]],
    });
  }

  zaboravljenaLozinka(event: Event): void {
    event.preventDefault();
    alert('Funkcionalnost resetovanja lozinke uskoro stiže. Kontaktirajte administratora.');
  }

  prijavaSe(): void {
    if (this.forma.invalid) return;
    this.ucitava.set(true);
    this.greska.set(null);

    this.auth
      .prijavi(this.forma.value)
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.router.navigate(['/']),
        error: () => {
          this.greska.set('Pogrešno korisničko ime ili lozinka.');
          this.ucitava.set(false);
        },
      });
  }
}
