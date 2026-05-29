import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Turnir, ITurnir, TipPrijave, StatusTurnira } from '../models/turnir.model';
import { RezultatiZreba, MecZrebanja } from '../models/mec-zrebanja.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TurnirService {
  private turniriIzvor = new BehaviorSubject<Turnir[]>([]);
  public turniri$ = this.turniriIzvor.asObservable();

  private izabraniTurnirIzvor = new BehaviorSubject<Turnir | null>(null);
  public izabraniTurnir$ = this.izabraniTurnirIzvor.asObservable();

  private ucitavanjeIzvor = new BehaviorSubject<boolean>(false);
  public ucitavanje$ = this.ucitavanjeIzvor.asObservable();

  constructor(private apiService: ApiService) {}

  ucitajSveTurnire(): void {
    this.ucitavanjeIzvor.next(true);
    this.apiService.get<Turnir[]>('/turniri')
      .pipe(
        tap(turniri => {
          this.turniriIzvor.next(turniri);
          this.ucitavanjeIzvor.next(false);
        })
      )
      .subscribe({
        error: () => this.ucitavanjeIzvor.next(false)
      });
  }

  uzmiSveTurnire(): Observable<Turnir[]> {
    return this.turniri$;
  }

  uzmiTurnirPoId(id: number): Observable<Turnir> {
    return this.apiService.get<Turnir>(`/turniri/${id}`);
  }

  izaberiTurnir(turnir: Turnir | null): void {
    this.izabraniTurnirIzvor.next(turnir);
  }

  uzmiIzabranogTurnira(): Observable<Turnir | null> {
    return this.izabraniTurnir$;
  }

  kreirajTurnir(turnir: ITurnir): Observable<Turnir> {
    return this.apiService.post<Turnir>('/turniri', turnir)
      .pipe(
        tap(() => this.ucitajSveTurnire())
      );
  }

  azurirajTurnir(id: number, turnir: ITurnir): Observable<Turnir> {
    return this.apiService.put<Turnir>(`/turniri/${id}`, turnir)
      .pipe(
        tap(() => this.ucitajSveTurnire())
      );
  }

  obrisiTurnir(id: number): Observable<any> {
    return this.apiService.delete<any>(`/turniri/${id}`)
      .pipe(
        tap(() => this.ucitajSveTurnire())
      );
  }

  pretraziTurnire(upit: string): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>(`/turniri?search=${upit}`);
  }

  getMojeTurnire(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/moj-klub/turniri');
  }

  getPrijavljeniTurniri(): Observable<any[]> {
    return this.apiService.get<any[]>('/moj-klub/prijavljeni-turniri');
  }

  getOrganizovaniTurniri(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/moj-klub/organizovani-turniri');
  }

  getStatistike(): Observable<{ aktivniTurniri: number; ukupnoKlubova: number; ukupnoTakmicara: number }> {
    return this.apiService.get('/statistike');
  }

  getPrijaveZaTurnir(turnirId: number): Observable<any[]> {
    return this.apiService.get<any[]>(`/turniri/${turnirId}/prijave`);
  }

  getUcesnici(turnirId: number): Observable<any> {
    return this.apiService.get<any>(`/turniri/${turnirId}/ucesnici`);
  }

  prijaviTakmicara(turnirId: number, takmicarId: number, tipoviPrijave: TipPrijave[]): Observable<any> {
    return this.apiService.post<any>(
      `/turniri/${turnirId}/prijava`,
      { takmicarId, tipoviPrijave }
    );
  }

  uzmiEligibilneKategorije(turnirId: number, takmicarId: number): Observable<TipPrijave[]> {
    return this.apiService.get<TipPrijave[]>(`/turniri/${turnirId}/eligibilne-kategorije?takmicarId=${takmicarId}`);
  }

  obrisiPrijavu(prijavaId: number): Observable<any> {
    return this.apiService.delete<any>(`/prijave/${prijavaId}`);
  }

  uzmiZreb(turnirId: number): Observable<RezultatiZreba> {
    return this.apiService.get<RezultatiZreba>(`/turniri/${turnirId}/draw`);
  }

  postavljPobednika(mecId: number, pobednikId: number): Observable<MecZrebanja[]> {
    return this.apiService.put<MecZrebanja[]>(`/turniri/mecevi/${mecId}/pobednik`, { pobednikId });
  }

  postaviStatusTurnira(turnirId: number, status: StatusTurnira): Observable<any> {
    return this.apiService.put<any>(`/turniri/${turnirId}/status`, { status });
  }

  getZahtevi(): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>('/admin/turniri/zahtevi');
  }

  odobriTurnir(id: number): Observable<any> {
    return this.apiService.post<any>(`/admin/turniri/${id}/odobri`, null);
  }

  odbijTurnir(id: number): Observable<any> {
    return this.apiService.post<any>(`/admin/turniri/${id}/odbij`, null);
  }

  generisiZreb(turnirId: number): Observable<any> {
    return this.apiService.post<any>(`/turniri/${turnirId}/zreb`, null);
  }

  obrisiZreb(turnirId: number): Observable<any> {
    return this.apiService.delete<any>(`/turniri/${turnirId}/draw`);
  }
}
