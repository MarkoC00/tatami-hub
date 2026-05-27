import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Klub, IKlub } from '../models/klub.model';
import { Observable, BehaviorSubject } from 'rxjs';
import { tap } from 'rxjs/operators';

@Injectable({
  providedIn: 'root'
})
export class KlubService {
  private kluboviBehavior = new BehaviorSubject<Klub[]>([]);
  public klubovi$ = this.kluboviBehavior.asObservable();

  private selectedKlubBehavior = new BehaviorSubject<Klub | null>(null);
  public selectedKlub$ = this.selectedKlubBehavior.asObservable();

  private loadingBehavior = new BehaviorSubject<boolean>(false);
  public loading$ = this.loadingBehavior.asObservable();

  constructor(private apiService: ApiService) {
    this.loadAllKlubovi();
  }

  /**
   * Load all clubs from the backend
   */
  loadAllKlubovi(): void {
    this.loadingBehavior.next(true);
    this.apiService.get<Klub[]>('/klubovi')
      .pipe(
        tap(klubovi => {
          this.kluboviBehavior.next(klubovi);
          this.loadingBehavior.next(false);
        })
      )
      .subscribe({
        error: (err) => {
          console.error('Error loading clubs:', err);
          this.loadingBehavior.next(false);
        }
      });
  }

  /**
   * Get all clubs (from cache)
   */
  getAllKlubovi(): Observable<Klub[]> {
    return this.klubovi$;
  }

  /**
   * Get club by ID
   */
  getKlubById(id: number): Observable<Klub> {
    return this.apiService.get<Klub>(`/klubovi/${id}`);
  }

  /**
   * Select a club
   */
  selectKlub(klub: Klub | null): void {
    this.selectedKlubBehavior.next(klub);
  }

  /**
   * Get selected club
   */
  getSelectedKlub(): Observable<Klub | null> {
    return this.selectedKlub$;
  }

  /**
   * Create a new club
   */
  createKlub(klub: IKlub): Observable<Klub> {
    return this.apiService.post<Klub>('/klubovi', klub)
      .pipe(
        tap(() => this.loadAllKlubovi())
      );
  }

  /**
   * Update an existing club
   */
  updateKlub(id: number, klub: IKlub): Observable<Klub> {
    return this.apiService.put<Klub>(`/klubovi/${id}`, klub)
      .pipe(
        tap(() => this.loadAllKlubovi())
      );
  }

  /**
   * Delete a club
   */
  deleteKlub(id: number): Observable<any> {
    return this.apiService.delete<any>(`/klubovi/${id}`)
      .pipe(
        tap(() => this.loadAllKlubovi())
      );
  }

  /**
   * Search clubs by name or location
   */
  searchKlubovi(query: string): Observable<Klub[]> {
    return this.apiService.get<Klub[]>(`/klubovi?search=${query}`);
  }
}
