import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Klub, IKlub } from '../models/klub.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class KlubService {
  private kluboviIzvor = new BehaviorSubject<Klub[]>([]);
  public klubovi$ = this.kluboviIzvor.asObservable();

  private izabraniKlubIzvor = new BehaviorSubject<Klub | null>(null);
  public izabraniKlub$ = this.izabraniKlubIzvor.asObservable();

  private ucitavanjeIzvor = new BehaviorSubject<boolean>(false);
  public ucitavanje$ = this.ucitavanjeIzvor.asObservable();

  constructor(private apiService: ApiService) {
    this.ucitajSveKlubove();
  }

  ucitajSveKlubove(): void {
    this.ucitavanjeIzvor.next(true);
    this.apiService.get<Klub[]>('/klubovi')
      .pipe(
        tap(klubovi => {
          this.kluboviIzvor.next(klubovi);
          this.ucitavanjeIzvor.next(false);
        })
      )
      .subscribe({
        error: () => this.ucitavanjeIzvor.next(false)
      });
  }

  uzmiSveKlubove(): Observable<Klub[]> {
    return this.klubovi$;
  }

  uzmiKlubPoId(id: number): Observable<Klub> {
    return this.apiService.get<Klub>(`/klubovi/${id}`);
  }

  izaberiKlub(klub: Klub | null): void {
    this.izabraniKlubIzvor.next(klub);
  }

  uzmiIzabraniKlub(): Observable<Klub | null> {
    return this.izabraniKlub$;
  }

  kreirajKlub(klub: IKlub): Observable<Klub> {
    return this.apiService.post<Klub>('/klubovi', klub)
      .pipe(
        tap(() => this.ucitajSveKlubove())
      );
  }

  azurirajKlub(id: number, klub: IKlub): Observable<Klub> {
    return this.apiService.put<Klub>(`/klubovi/${id}`, klub)
      .pipe(
        tap(() => this.ucitajSveKlubove())
      );
  }

  obrisiKlub(id: number): Observable<any> {
    return this.apiService.delete<any>(`/klubovi/${id}`)
      .pipe(
        tap(() => this.ucitajSveKlubove())
      );
  }

  pretraziKlubove(upit: string): Observable<Klub[]> {
    return this.apiService.get<Klub[]>(`/klubovi?search=${upit}`);
  }
}
