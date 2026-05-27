import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Turnir, ITurnir } from '../models/turnir.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TurnirService {
  private turniriBehavior = new BehaviorSubject<Turnir[]>([]);
  public turniri$ = this.turniriBehavior.asObservable();

  private selectedTurnirBehavior = new BehaviorSubject<Turnir | null>(null);
  public selectedTurnir$ = this.selectedTurnirBehavior.asObservable();

  private loadingBehavior = new BehaviorSubject<boolean>(false);
  public loading$ = this.loadingBehavior.asObservable();

  constructor(private apiService: ApiService) {
    this.loadAllTurniri();
  }

  /**
   * Load all tournaments from the backend
   */
  loadAllTurniri(): void {
    this.loadingBehavior.next(true);
    this.apiService.get<Turnir[]>('/turniri')
      .pipe(
        tap(turniri => {
          this.turniriBehavior.next(turniri);
          this.loadingBehavior.next(false);
        })
      )
      .subscribe({
        error: (err) => {
          console.error('Error loading tournaments:', err);
          this.loadingBehavior.next(false);
        }
      });
  }

  /**
   * Get all tournaments (from cache)
   */
  getAllTurniri(): Observable<Turnir[]> {
    return this.turniri$;
  }

  /**
   * Get tournament by ID
   */
  getTurnirById(id: number): Observable<Turnir> {
    return this.apiService.get<Turnir>(`/turniri/${id}`);
  }

  /**
   * Select a tournament
   */
  selectTurnir(turnir: Turnir | null): void {
    this.selectedTurnirBehavior.next(turnir);
  }

  /**
   * Get selected tournament
   */
  getSelectedTurnir(): Observable<Turnir | null> {
    return this.selectedTurnir$;
  }

  /**
   * Create a new tournament
   */
  createTurnir(turnir: ITurnir): Observable<Turnir> {
    return this.apiService.post<Turnir>('/turniri', turnir)
      .pipe(
        tap(() => this.loadAllTurniri())
      );
  }

  /**
   * Update an existing tournament
   */
  updateTurnir(id: number, turnir: ITurnir): Observable<Turnir> {
    return this.apiService.put<Turnir>(`/turniri/${id}`, turnir)
      .pipe(
        tap(() => this.loadAllTurniri())
      );
  }

  /**
   * Delete a tournament
   */
  deleteTurnir(id: number): Observable<any> {
    return this.apiService.delete<any>(`/turniri/${id}`)
      .pipe(
        tap(() => this.loadAllTurniri())
      );
  }

  /**
   * Search tournaments by name or location
   */
  searchTurniri(query: string): Observable<Turnir[]> {
    return this.apiService.get<Turnir[]>(`/turniri?search=${query}`);
  }

  /**
   * Get tournament draw/bracket
   */
  getTournamentDraw(turnirId: number): Observable<any> {
    return this.apiService.get<any>(`/turniri/${turnirId}/izvlacenje`);
  }
}
