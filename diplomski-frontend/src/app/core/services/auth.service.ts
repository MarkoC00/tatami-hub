import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { ILoginRequest, IRegisterRequest, ITokenOdgovor, Uloga } from '../models/auth.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly TOKEN_KEY     = 'diplomski_token';
  private readonly IME_KEY       = 'diplomski_korisnik_ime';
  private readonly ULOGA_KEY     = 'diplomski_uloga';
  private readonly KLUB_ID_KEY   = 'diplomski_klub_id';
  private readonly apiUrl        = 'http://localhost:5000';

  private _token    = signal<string | null>(localStorage.getItem(this.TOKEN_KEY));
  private _ime      = signal<string | null>(localStorage.getItem(this.IME_KEY));
  private _uloga    = signal<string | null>(localStorage.getItem(this.ULOGA_KEY));
  private _klubId   = signal<number | null>(this.loadKlubId());

  readonly isLoggedIn  = computed(() => !!this._token());
  readonly isAdmin     = computed(() => this._uloga() === Uloga.Admin);
  readonly isKlub      = computed(() => this._uloga() === Uloga.Klub);
  readonly korisnikIme = computed(() => this._ime());
  readonly klubId      = computed(() => this._klubId());

  constructor(private http: HttpClient, private router: Router) {}

  login(request: ILoginRequest): Observable<ITokenOdgovor> {
    return this.http.post<ITokenOdgovor>(`${this.apiUrl}/auth/prijava`, {
      korisnikIme: request.korisnikIme,
      lozinka: request.lozinka
    }).pipe(
      tap(odgovor => this.sacuvajSesiju(odgovor))
    );
  }

  register(request: IRegisterRequest): Observable<ITokenOdgovor> {
    return this.http.post<ITokenOdgovor>(`${this.apiUrl}/auth/registracija`, {
      korisnikIme: request.korisnikIme,
      lozinka: request.lozinka,
      klubNaziv: request.klubNaziv,
      grad: request.grad,
      drzava: request.drzava,
      adresa: request.adresa,
      postanskiBroj: request.postanskiBroj,
      brojTelefona: request.brojTelefona,
      email: request.email,
      trener: request.trener
    }).pipe(
      tap(odgovor => this.sacuvajSesiju(odgovor))
    );
  }

  logout(): void {
    localStorage.removeItem(this.TOKEN_KEY);
    localStorage.removeItem(this.IME_KEY);
    localStorage.removeItem(this.ULOGA_KEY);
    localStorage.removeItem(this.KLUB_ID_KEY);
    this._token.set(null);
    this._ime.set(null);
    this._uloga.set(null);
    this._klubId.set(null);
    this.router.navigate(['/']);
  }

  getToken(): string | null {
    return this._token();
  }

  private sacuvajSesiju(odgovor: ITokenOdgovor): void {
    localStorage.setItem(this.TOKEN_KEY, odgovor.token);
    localStorage.setItem(this.IME_KEY, odgovor.korisnikIme);
    localStorage.setItem(this.ULOGA_KEY, odgovor.uloga.toString());
    if (odgovor.klubId != null) {
      localStorage.setItem(this.KLUB_ID_KEY, odgovor.klubId.toString());
    } else {
      localStorage.removeItem(this.KLUB_ID_KEY);
    }
    this._token.set(odgovor.token);
    this._ime.set(odgovor.korisnikIme);
    this._uloga.set(odgovor.uloga.toString());
    this._klubId.set(odgovor.klubId ?? null);
  }

  private loadKlubId(): number | null {
    const v = localStorage.getItem(this.KLUB_ID_KEY);
    return v ? parseInt(v, 10) : null;
  }
}
