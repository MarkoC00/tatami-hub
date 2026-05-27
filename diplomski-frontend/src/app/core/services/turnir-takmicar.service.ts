import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { TurnirTakmicar, ITurnirTakmicar } from '../models/turnir-takmicar.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TurnirTakmicarService {
  private prijaveBehavior = new BehaviorSubject<TurnirTakmicar[]>([]);
  public prijave$ = this.prijaveBehavior.asObservable();

  private loadingBehavior = new BehaviorSubject<boolean>(false);
  public loading$ = this.loadingBehavior.asObservable();

  constructor(private apiService: ApiService) { }

  /**
   * Get all registrations for a tournament
   */
  getPrijaveByTurnir(turnirId: number): Observable<TurnirTakmicar[]> {
    this.loadingBehavior.next(true);
    return this.apiService.get<TurnirTakmicar[]>(`/turniri/${turnirId}/prijave`)
      .pipe(
        tap(prijave => {
          this.prijaveBehavior.next(prijave);
          this.loadingBehavior.next(false);
        })
      );
  }

  /**
   * Register a competitor for a tournament
   */
  registerTakmicarForTurnir(turnirId: number, takmicarId: number, tipPrijave: any): Observable<TurnirTakmicar> {
    this.loadingBehavior.next(true);
    return this.apiService.post<TurnirTakmicar>(
      `/turniri/${turnirId}/prijava?takmicarId=${takmicarId}&tipPrijave=${tipPrijave}`,
      {}
    )
      .pipe(
        tap(() => {
          this.loadingBehavior.next(false);
        })
      );
  }

  /**
   * Get all registrations (from cache)
   */
  getAllPrijave(): Observable<TurnirTakmicar[]> {
    return this.prijave$;
  }

  /**
   * Delete a registration
   */
  deletePrijava(id: number): Observable<any> {
    return this.apiService.delete<any>(`/turniri-takmicari/${id}`)
      .pipe(
        tap(() => {
          // Reload current prijave
          const current = this.prijaveBehavior.value;
          const updated = current.filter(p => p.id !== id);
          this.prijaveBehavior.next(updated);
        })
      );
  }
}
