import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Takmicar, ITakmicar } from '../models/takmicar.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TakmicarService {
  private takmicariIzvor = new BehaviorSubject<Takmicar[]>([]);
  public takmicari$ = this.takmicariIzvor.asObservable();

  private izabraniTakmicarIzvor = new BehaviorSubject<Takmicar | null>(null);
  public izabraniTakmicar$ = this.izabraniTakmicarIzvor.asObservable();

  private ucitavanjeIzvor = new BehaviorSubject<boolean>(false);
  public ucitavanje$ = this.ucitavanjeIzvor.asObservable();

  constructor(private apiService: ApiService) {
    this.ucitajSveTakmicara();
  }

  ucitajSveTakmicara(): void {
    this.ucitavanjeIzvor.next(true);
    this.apiService.get<Takmicar[]>('/takmicari')
      .pipe(
        tap(takmicari => {
          this.takmicariIzvor.next(takmicari);
          this.ucitavanjeIzvor.next(false);
        })
      )
      .subscribe({
        error: () => this.ucitavanjeIzvor.next(false)
      });
  }

  uzmiSveTakmicara(): Observable<Takmicar[]> {
    return this.takmicari$;
  }

  uzmiTakmicaraPoId(id: number): Observable<Takmicar> {
    return this.apiService.get<Takmicar>(`/takmicari/${id}`);
  }

  uzmiTakmicareZaKlub(klubId: number): Observable<Takmicar[]> {
    return this.apiService.get<Takmicar[]>(`/takmicari?klubId=${klubId}`);
  }

  ucitajTakmicareZaKlub(klubId: number): void {
    this.ucitavanjeIzvor.next(true);
    this.uzmiTakmicareZaKlub(klubId).subscribe({
      next: t => { this.takmicariIzvor.next(t); this.ucitavanjeIzvor.next(false); },
      error: () => this.ucitavanjeIzvor.next(false)
    });
  }

  izaberiTakmicara(takmicar: Takmicar | null): void {
    this.izabraniTakmicarIzvor.next(takmicar);
  }

  uzmiIzabranogTakmicara(): Observable<Takmicar | null> {
    return this.izabraniTakmicar$;
  }

  kreirajTakmicara(takmicar: ITakmicar): Observable<Takmicar> {
    return this.apiService.post<Takmicar>('/takmicari', takmicar)
      .pipe(
        tap(() => this.ucitajSveTakmicara())
      );
  }

  azurirajTakmicara(id: number, takmicar: ITakmicar): Observable<Takmicar> {
    return this.apiService.put<Takmicar>(`/takmicari/${id}`, takmicar)
      .pipe(
        tap(() => this.ucitajSveTakmicara())
      );
  }

  obrisiTakmicara(id: number): Observable<any> {
    return this.apiService.delete<any>(`/takmicari/${id}`)
      .pipe(
        tap(() => this.ucitajSveTakmicara())
      );
  }

  pretraziTakmicara(upit: string): Observable<Takmicar[]> {
    return this.apiService.get<Takmicar[]>(`/takmicari?search=${upit}`);
  }
}
