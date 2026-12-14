import { Component, DestroyRef, inject, signal, ChangeDetectionStrategy } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { balkanskiTelefon, porukaTelefona } from '../../../core/validators/telefon.validator';
import { UnosLozinkeComponent } from '../../../shared/components/unos-lozinke/unos-lozinke.component';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, UnosLozinkeComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './register.component.html',
  styleUrl: './register.component.css',
})
export class RegisterComponent {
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
      korisnikIme: ['', [Validators.required, Validators.minLength(3)]],
      lozinka: ['', [Validators.required, Validators.minLength(4)]],
      klubNaziv: ['', [Validators.required]],
      grad: ['', [Validators.required]],
      drzava: ['', [Validators.required]],
      adresa: ['', [Validators.required]],
      postanskiBroj: ['', [Validators.required, Validators.pattern(/^\d+$/)]],
      brojTelefona: ['', [Validators.required, balkanskiTelefon()]],
      email: ['', [Validators.required, Validators.email]],
      trener: [''],
    });
  }

  /** Poruka o grešci za broj telefona; prikazuje se već dok korisnik kuca. */
  porukaTelefona(): string | null {
    return porukaTelefona(this.forma.get('brojTelefona'), 'Broj telefona je obavezan.');
  }

  prikaziLozinku = false;
  preklopiLozinku(): void {
    this.prikaziLozinku = !this.prikaziLozinku;
  }

  registrujSe(): void {
    if (this.forma.invalid) {
      this.forma.markAllAsTouched();
      return;
    }
    this.ucitava.set(true);
    this.greska.set(null);

    const vrednosti = this.forma.value;
    this.auth
      .registruj({
        ...vrednosti,
        postanskiBroj: parseInt(vrednosti.postanskiBroj, 10),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: () => this.router.navigate(['/']),
        error: (err) => {
          this.greska.set(
            err.status === 409
              ? 'Korisničko ime je već zauzeto.'
              : 'Registracija nije uspela. Pokušajte ponovo.',
          );
          this.ucitava.set(false);
        },
      });
  }

  polje(ime: string) {
    return this.forma.get(ime);
  }

  jeNeispravno(ime: string): boolean {
    const ctrl = this.polje(ime);
    return !!(ctrl?.invalid && ctrl?.touched);
  }

  imaGresku(ime: string, tip: string): boolean {
    const ctrl = this.polje(ime);
    return !!(ctrl?.touched && ctrl?.hasError(tip));
  }
}
