import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import {
  ISezona,
  ISezonaKonfiguracija,
  IUzrasnaKategorija,
  ITezinskaKategorija,
  IKataKategorija,
  IUzrasnaKategorijaTemplate
} from '../models/sezona.model';

@Injectable({ providedIn: 'root' })
export class SezonaService {
  constructor(private api: ApiService) {}

  // ===== Sezone =====
  uzmiSezone(): Observable<ISezona[]> {
    return this.api.get<ISezona[]>('/sezone');
  }

  uzmiKonfiguraciju(sezonaId: number): Observable<ISezonaKonfiguracija> {
    return this.api.get<ISezonaKonfiguracija>(`/sezone/${sezonaId}`);
  }

  /** Uzrasne kategorije sezone turnira (dostupno klubu; /sezone/{id} je samo za admina). */
  uzmiUzrasneZaTurnir(turnirId: number): Observable<IUzrasnaKategorija[]> {
    return this.api.get<IUzrasnaKategorija[]>(`/turniri/${turnirId}/uzrasne-kategorije`);
  }

  kreirajSezonu(sezona: Partial<ISezona>): Observable<ISezona> {
    return this.api.post<ISezona>('/sezone', sezona);
  }

  azurirajSezonu(id: number, sezona: Partial<ISezona>): Observable<ISezona> {
    return this.api.put<ISezona>(`/sezone/${id}`, sezona);
  }

  obrisiSezonu(id: number): Observable<void> {
    return this.api.delete<void>(`/sezone/${id}`);
  }

  // ===== Sabloni uzrasnih kategorija =====
  uzmiUzrasneTemplates(): Observable<IUzrasnaKategorijaTemplate[]> {
    return this.api.get<IUzrasnaKategorijaTemplate[]>('/uzrasne-templates');
  }

  // ===== Uzrasne kategorije =====
  dodajUzrasnu(sezonaId: number, k: Partial<IUzrasnaKategorija>): Observable<IUzrasnaKategorija> {
    return this.api.post<IUzrasnaKategorija>(`/sezone/${sezonaId}/uzrasne`, k);
  }

  azurirajUzrasnu(id: number, k: Partial<IUzrasnaKategorija>): Observable<IUzrasnaKategorija> {
    return this.api.put<IUzrasnaKategorija>(`/uzrasne/${id}`, k);
  }

  obrisiUzrasnu(id: number): Observable<void> {
    return this.api.delete<void>(`/uzrasne/${id}`);
  }

  // ===== Tezinske kategorije =====
  dodajTezinsku(sezonaId: number, k: Partial<ITezinskaKategorija>): Observable<ITezinskaKategorija> {
    return this.api.post<ITezinskaKategorija>(`/sezone/${sezonaId}/tezinske`, k);
  }

  azurirajTezinsku(id: number, k: Partial<ITezinskaKategorija>): Observable<ITezinskaKategorija> {
    return this.api.put<ITezinskaKategorija>(`/tezinske/${id}`, k);
  }

  obrisiTezinsku(id: number): Observable<void> {
    return this.api.delete<void>(`/tezinske/${id}`);
  }

  // ===== Kata kategorije =====
  dodajKata(sezonaId: number, k: Partial<IKataKategorija>): Observable<IKataKategorija> {
    return this.api.post<IKataKategorija>(`/sezone/${sezonaId}/kata`, k);
  }

  azurirajKata(id: number, k: Partial<IKataKategorija>): Observable<IKataKategorija> {
    return this.api.put<IKataKategorija>(`/kata/${id}`, k);
  }

  obrisiKata(id: number): Observable<void> {
    return this.api.delete<void>(`/kata/${id}`);
  }
}
