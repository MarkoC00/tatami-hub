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
  private readonly KLJUC_TOKENA   = 'diplomski_token';
  private readonly KLJUC_IMENA    = 'diplomski_korisnik_ime';
  private readonly KLJUC_ULOGE    = 'diplomski_uloga';
  private readonly KLJUC_KLUB_ID  = 'diplomski_klub_id';
  private readonly urlApi         = 'http://localhost:5000';

  private _token    = signal<string | null>(localStorage.getItem(this.KLJUC_TOKENA));
  private _ime      = signal<string | null>(localStorage.getItem(this.KLJUC_IMENA));
  private _uloga    = signal<string | null>(localStorage.getItem(this.KLJUC_ULOGE));
  private _klubId   = signal<number | null>(this.ucitajKlubId());

  readonly jePrijavljen = computed(() => !!this._token());
  readonly jeAdmin      = computed(() => this._uloga() === Uloga.Admin);
  readonly isKlub       = computed(() => this._uloga() === Uloga.Klub);
  readonly korisnikIme  = computed(() => this._ime());
  readonly klubId       = computed(() => this._klubId());

  constructor(private http: HttpClient, private router: Router) {}

  prijavi(zahtev: ILoginRequest): Observable<ITokenOdgovor> {
    return this.http.post<ITokenOdgovor>(`${this.urlApi}/auth/prijava`, {
      korisnikIme: zahtev.korisnikIme,
      lozinka: zahtev.lozinka
    }).pipe(
      tap(odgovor => this.sacuvajSesiju(odgovor))
    );
  }

  registruj(zahtev: IRegisterRequest): Observable<ITokenOdgovor> {
    return this.http.post<ITokenOdgovor>(`${this.urlApi}/auth/registracija`, {
      korisnikIme: zahtev.korisnikIme,
      lozinka: zahtev.lozinka,
      klubNaziv: zahtev.klubNaziv,
      grad: zahtev.grad,
      drzava: zahtev.drzava,
      adresa: zahtev.adresa,
      postanskiBroj: zahtev.postanskiBroj,
      brojTelefona: zahtev.brojTelefona,
      email: zahtev.email,
      trener: zahtev.trener
    }).pipe(
      tap(odgovor => this.sacuvajSesiju(odgovor))
    );
  }

  odjavi(): void {
    localStorage.removeItem(this.KLJUC_TOKENA);
    localStorage.removeItem(this.KLJUC_IMENA);
    localStorage.removeItem(this.KLJUC_ULOGE);
    localStorage.removeItem(this.KLJUC_KLUB_ID);
    this._token.set(null);
    this._ime.set(null);
    this._uloga.set(null);
    this._klubId.set(null);
    this.router.navigate(['/']);
  }

  uzmiToken(): string | null {
    return this._token();
  }

  private sacuvajSesiju(odgovor: ITokenOdgovor): void {
    localStorage.setItem(this.KLJUC_TOKENA, odgovor.token);
    localStorage.setItem(this.KLJUC_IMENA, odgovor.korisnikIme);
    localStorage.setItem(this.KLJUC_ULOGE, odgovor.uloga.toString());
    if (odgovor.klubId != null) {
      localStorage.setItem(this.KLJUC_KLUB_ID, odgovor.klubId.toString());
    } else {
      localStorage.removeItem(this.KLJUC_KLUB_ID);
    }
    this._token.set(odgovor.token);
    this._ime.set(odgovor.korisnikIme);
    this._uloga.set(odgovor.uloga.toString());
    this._klubId.set(odgovor.klubId ?? null);
  }

  private ucitajKlubId(): number | null {
    const v = localStorage.getItem(this.KLJUC_KLUB_ID);
    return v ? parseInt(v, 10) : null;
  }
}
