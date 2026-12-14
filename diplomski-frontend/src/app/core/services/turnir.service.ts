import { Injectable, signal } from '@angular/core';
import { ApiService } from './api.service';
import { Turnir, ITurnir, TipPrijave, StatusTurnira } from '../models/turnir.model';
import { RezultatiZreba, MecZrebanja } from '../models/mec-zrebanja.model';
import { PaginiraniOdgovor } from '../models/paginacija.model';
import { DostupneKategorije, IzborKategorija } from '../models/dostupne-kategorije.model';
import { Observable, forkJoin, of } from 'rxjs';
import { map, switchMap, tap } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class TurnirService {
  private readonly _turniri = signal<Turnir[]>([]);
  readonly turniri = this._turniri.asReadonly();
  readonly ucitavanje = signal(false);

  constructor(private apiService: ApiService) {}

  /**
   * Učitava SVE turnire. Backend vraća najviše 100 po strani (veći zahtev vrati samo 20),
   * pa se prvo uzme prva strana, a ostale strane se traže paralelno i spajaju.
   */
  ucitajSveTurnire(): void {
    this.ucitavanje.set(true);
    const strana = (broj: number) =>
      this.apiService.get<PaginiraniOdgovor<Turnir>>(`/turniri?stranica=${broj}&velicinaStranice=${TurnirService.VELICINA_STRANE_API}`);

    strana(1).pipe(
      switchMap(prva => {
        const brojStrana = Math.ceil(prva.ukupno / TurnirService.VELICINA_STRANE_API);
        if (brojStrana <= 1) return of(prva.stavke);
        const ostale = Array.from({ length: brojStrana - 1 }, (_, i) => strana(i + 2));
        return forkJoin(ostale).pipe(map(odgovori => [prva, ...odgovori].flatMap(o => o.stavke)));
      })
    ).subscribe({
      next: svi => { this._turniri.set(svi); this.ucitavanje.set(false); },
      error: () => this.ucitavanje.set(false)
    });
  }

  /** Najveća strana koju backend prihvata (GET /turniri). */
  static readonly VELICINA_STRANE_API = 100;

  uzmiTurnirPoId(id: number): Observable<Turnir> {
    return this.apiService.get<Turnir>(`/turniri/${id}`);
  }

  kreirajTurnir(turnir: ITurnir): Observable<Turnir> {
    return this.apiService.post<Turnir>('/turniri', turnir).pipe(
      tap(() => this.ucitajSveTurnire())
    );
  }

  azurirajTurnir(id: number, turnir: ITurnir): Observable<Turnir> {
    return this.apiService.put<Turnir>(`/turniri/${id}`, turnir).pipe(
      tap(() => this.ucitajSveTurnire())
    );
  }

  obrisiTurnir(id: number): Observable<void> {
    return this.apiService.delete<void>(`/turniri/${id}`).pipe(
      tap(() => this.ucitajSveTurnire())
    );
  }

  getMojeTurnire(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/moj-klub/turniri');
  }

  getPrijavljeniTurniri(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/moj-klub/prijavljeni-turniri');
  }

  getOrganizovaniTurniri(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/moj-klub/organizovani-turniri');
  }

  getStatistike(): Observable<{ aktivniTurniri: number; ukupnoKlubova: number; ukupnoTakmicara: number }> {
    return this.apiService.get('/statistike');
  }

  getPrijaveZaTurnir(turnirId: number): Observable<unknown[]> {
    return this.apiService
      .get<{ stavke: unknown[]; ukupno: number; stranica: number; velicinaStranice: number }>(
        `/turniri/${turnirId}/prijave?stranica=1&velicinaStranice=1000`
      )
      .pipe(map(r => r.stavke));
  }

  getUcesnici(turnirId: number): Observable<unknown> {
    return this.apiService.get<unknown>(`/turniri/${turnirId}/ucesnici`);
  }

  /**
   * Prijava takmičara. `izbor` nosi konkretne kategorije (kata: više, borbe: jedna);
   * bez njega backend kategoriju određuje automatski pri žrebu.
   */
  prijaviTakmicara(turnirId: number, takmicarId: number, tipoviPrijave: TipPrijave[], izbor: IzborKategorija = {}): Observable<unknown> {
    return this.apiService.post<unknown>(`/turniri/${turnirId}/prijava`, { takmicarId, tipoviPrijave, ...izbor });
  }

  uzmiDostupneKategorije(turnirId: number, takmicarId: number): Observable<DostupneKategorije> {
    return this.apiService.get<DostupneKategorije>(`/turniri/${turnirId}/dostupne-kategorije?takmicarId=${takmicarId}`);
  }

  uzmiEligibilneKategorije(turnirId: number, takmicarId: number): Observable<TipPrijave[]> {
    return this.apiService.get<TipPrijave[]>(`/turniri/${turnirId}/eligibilne-kategorije?takmicarId=${takmicarId}`);
  }

  obrisiPrijavu(prijavaId: number): Observable<void> {
    return this.apiService.delete<void>(`/prijave/${prijavaId}`);
  }

  uzmiZreb(turnirId: number): Observable<RezultatiZreba> {
    return this.apiService.get<RezultatiZreba>(`/turniri/${turnirId}/draw`);
  }

  postavljPobednika(mecId: number, pobednikId: number): Observable<MecZrebanja[]> {
    return this.apiService.put<MecZrebanja[]>(`/turniri/mecevi/${mecId}/pobednik`, { pobednikId });
  }

  postaviStatusTurnira(turnirId: number, status: StatusTurnira): Observable<unknown> {
    return this.apiService.put<unknown>(`/turniri/${turnirId}/status`, { status });
  }

  getZahtevi(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/admin/turniri/zahtevi');
  }

  odobriTurnir(id: number): Observable<unknown> {
    return this.apiService.post<unknown>(`/admin/turniri/${id}/odobri`, null);
  }

  odbijTurnir(id: number): Observable<unknown> {
    return this.apiService.post<unknown>(`/admin/turniri/${id}/odbij`, null);
  }

  generisiZreb(turnirId: number): Observable<unknown> {
    return this.apiService.post<unknown>(`/turniri/${turnirId}/zreb`, null);
  }

  obrisiZreb(turnirId: number): Observable<void> {
    return this.apiService.delete<void>(`/turniri/${turnirId}/draw`);
  }
}
