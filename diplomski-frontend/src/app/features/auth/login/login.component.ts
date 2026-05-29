import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { UnosLozinkeComponent } from '../../../shared/components/unos-lozinke/unos-lozinke.component';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink, UnosLozinkeComponent],
  templateUrl: './login.component.html',
  styleUrl: './login.component.css'
})
export class LoginComponent {
  forma: FormGroup;
  greska: string | null = null;
  ucitava = false;

  constructor(private fb: FormBuilder, private auth: AuthService, private router: Router) {
    this.forma = this.fb.group({
      korisnikIme: ['', [Validators.required]],
      lozinka: ['', [Validators.required]]
    });
  }

  zaboravljenaLozinka(event: Event): void {
    event.preventDefault();
    alert('Funkcionalnost resetovanja lozinke uskoro stiže. Kontaktirajte administratora.');
  }

  prijavaSe(): void {
    if (this.forma.invalid) return;
    this.ucitava = true;
    this.greska = null;

    this.auth.prijavi(this.forma.value).subscribe({
      next: () => this.router.navigate(['/']),
      error: () => {
        this.greska = 'Pogrešno korisničko ime ili lozinka.';
        this.ucitava = false;
      }
    });
  }
}
