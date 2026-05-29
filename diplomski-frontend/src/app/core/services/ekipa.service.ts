import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService } from './api.service';
import { IEkipa, IEkipaKreiranje } from '../models/ekipa.model';

@Injectable({ providedIn: 'root' })
export class EkipaService {
  constructor(private api: ApiService) {}

  uzmiZaTurnir(turnirId: number): Observable<IEkipa[]> {
    return this.api.get<IEkipa[]>(`/turniri/${turnirId}/ekipe`);
  }

  kreirajKata(turnirId: number, dto: IEkipaKreiranje): Observable<IEkipa> {
    return this.api.post<IEkipa>(`/turniri/${turnirId}/ekipe/kata`, dto);
  }

  kreirajKumite(turnirId: number, dto: IEkipaKreiranje): Observable<IEkipa> {
    return this.api.post<IEkipa>(`/turniri/${turnirId}/ekipe/kumite`, dto);
  }

  azuriraj(id: number, dto: IEkipaKreiranje): Observable<IEkipa> {
    return this.api.put<IEkipa>(`/ekipe/${id}`, dto);
  }

  obrisi(id: number): Observable<void> {
    return this.api.delete<void>(`/ekipe/${id}`);
  }
}
