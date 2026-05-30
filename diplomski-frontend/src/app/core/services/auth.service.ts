import { Injectable, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { tap } from 'rxjs/operators';
import { Observable } from 'rxjs';
import { ILoginRequest, IRegisterRequest, ITokenOdgovor, Uloga } from '../models/auth.model';
import { environment } from '../../../environments/environment';
import { KLJUC_TOKENA, KLJUC_IMENA, KLJUC_ULOGE, KLJUC_KLUB_ID } from '../constants/auth-konstante';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly urlApi         = environment.apiUrl;

  private _token    = signal<string | null>(localStorage.getItem(KLJUC_TOKENA));
  private _ime      = signal<string | null>(localStorage.getItem(KLJUC_IMENA));
  private _uloga    = signal<string | null>(localStorage.getItem(KLJUC_ULOGE));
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
    localStorage.removeItem(KLJUC_TOKENA);
    localStorage.removeItem(KLJUC_IMENA);
    localStorage.removeItem(KLJUC_ULOGE);
    localStorage.removeItem(KLJUC_KLUB_ID);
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
    localStorage.setItem(KLJUC_TOKENA, odgovor.token);
    localStorage.setItem(KLJUC_IMENA, odgovor.korisnikIme);
    localStorage.setItem(KLJUC_ULOGE, odgovor.uloga.toString());
    if (odgovor.klubId != null) {
      localStorage.setItem(KLJUC_KLUB_ID, odgovor.klubId.toString());
    } else {
      localStorage.removeItem(KLJUC_KLUB_ID);
    }
    this._token.set(odgovor.token);
    this._ime.set(odgovor.korisnikIme);
    this._uloga.set(odgovor.uloga.toString());
    this._klubId.set(odgovor.klubId ?? null);
  }

  private ucitajKlubId(): number | null {
    const v = localStorage.getItem(KLJUC_KLUB_ID);
    return v ? parseInt(v, 10) : null;
  }
}
