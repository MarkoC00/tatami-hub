import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Takmicar, ITakmicar } from '../models/takmicar.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class TakmicarService {
  private takmicariaBehavior = new BehaviorSubject<Takmicar[]>([]);
  public takmicari$ = this.takmicariaBehavior.asObservable();

  private selectedTakmicarBehavior = new BehaviorSubject<Takmicar | null>(null);
  public selectedTakmicar$ = this.selectedTakmicarBehavior.asObservable();

  private loadingBehavior = new BehaviorSubject<boolean>(false);
  public loading$ = this.loadingBehavior.asObservable();

  constructor(private apiService: ApiService) {
    this.loadAllTakmicari();
  }

  /**
   * Load all competitors from the backend
   */
  loadAllTakmicari(): void {
    this.loadingBehavior.next(true);
    this.apiService.get<Takmicar[]>('/takmicari')
      .pipe(
        tap(takmicari => {
          this.takmicariaBehavior.next(takmicari);
          this.loadingBehavior.next(false);
        })
      )
      .subscribe({
        error: (err) => {
          console.error('Error loading competitors:', err);
          this.loadingBehavior.next(false);
        }
      });
  }

  /**
   * Get all competitors (from cache)
   */
  getAllTakmicari(): Observable<Takmicar[]> {
    return this.takmicari$;
  }

  /**
   * Get competitor by ID
   */
  getTakmicarById(id: number): Observable<Takmicar> {
    return this.apiService.get<Takmicar>(`/takmicari/${id}`);
  }

  /**
   * Get competitors filtered by club ID
   */
  getTakmicarByKlubId(klubId: number): Observable<Takmicar[]> {
    return this.apiService.get<Takmicar[]>(`/takmicari?klubId=${klubId}`);
  }

  /**
   * Reload competitors for a specific club into the shared stream
   */
  loadTakmicariZaKlub(klubId: number): void {
    this.loadingBehavior.next(true);
    this.getTakmicarByKlubId(klubId).subscribe({
      next: t => { this.takmicariaBehavior.next(t); this.loadingBehavior.next(false); },
      error: () => this.loadingBehavior.next(false)
    });
  }

  /**
   * Select a competitor
   */
  selectTakmicar(takmicar: Takmicar | null): void {
    this.selectedTakmicarBehavior.next(takmicar);
  }

  /**
   * Get selected competitor
   */
  getSelectedTakmicar(): Observable<Takmicar | null> {
    return this.selectedTakmicar$;
  }

  /**
   * Create a new competitor
   */
  createTakmicar(takmicar: ITakmicar): Observable<Takmicar> {
    return this.apiService.post<Takmicar>('/takmicari', takmicar)
      .pipe(
        tap(() => this.loadAllTakmicari())
      );
  }

  /**
   * Update an existing competitor
   */
  updateTakmicar(id: number, takmicar: ITakmicar): Observable<Takmicar> {
    return this.apiService.put<Takmicar>(`/takmicari/${id}`, takmicar)
      .pipe(
        tap(() => this.loadAllTakmicari())
      );
  }

  /**
   * Delete a competitor
   */
  deleteTakmicar(id: number): Observable<any> {
    return this.apiService.delete<any>(`/takmicari/${id}`)
      .pipe(
        tap(() => this.loadAllTakmicari())
      );
  }

  /**
   * Search competitors by name
   */
  searchTakmicari(query: string): Observable<Takmicar[]> {
    return this.apiService.get<Takmicar[]>(`/takmicari?search=${query}`);
  }
}
