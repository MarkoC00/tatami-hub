import { Injectable, signal } from '@angular/core';
import { ApiService } from './api.service';
import { Klub, IKlub } from '../models/klub.model';
import { PaginiraniOdgovor } from '../models/paginacija.model';
import { Observable } from 'rxjs';
import { map, tap } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class KlubService {
  private readonly _klubovi = signal<Klub[]>([]);
  readonly klubovi = this._klubovi.asReadonly();
  readonly ucitavanje = signal(false);

  constructor(private apiService: ApiService) {}

  ucitajSveKlubove(): void {
    this.ucitavanje.set(true);
    this.apiService.get<PaginiraniOdgovor<Klub>>('/klubovi?stranica=1&velicinaStranice=1000').subscribe({
      next: r => { this._klubovi.set(r.stavke); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }

  uzmiKlubPoId(id: number): Observable<Klub> {
    return this.apiService.get<Klub>(`/klubovi/${id}`);
  }

  azurirajKlub(id: number, klub: IKlub): Observable<Klub> {
    return this.apiService.put<Klub>(`/klubovi/${id}`, klub).pipe(
      tap(() => this.ucitajSveKlubove())
    );
  }

  obrisiKlub(id: number): Observable<void> {
    return this.apiService.delete<void>(`/klubovi/${id}`).pipe(
      tap(() => this.ucitajSveKlubove())
    );
  }
}
