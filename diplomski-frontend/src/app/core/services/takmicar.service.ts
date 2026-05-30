import { Injectable } from '@angular/core';
import { ApiService } from './api.service';
import { Takmicar, ITakmicar } from '../models/takmicar.model';
import { PaginiraniOdgovor } from '../models/paginacija.model';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

@Injectable({ providedIn: 'root' })
export class TakmicarService {
  constructor(private apiService: ApiService) {}

  uzmiTakmicareZaKlub(klubId: number): Observable<Takmicar[]> {
    return this.apiService
      .get<PaginiraniOdgovor<Takmicar>>(`/takmicari?klubId=${klubId}&stranica=1&velicinaStranice=1000`)
      .pipe(map(r => r.stavke));
  }

  kreirajTakmicara(takmicar: ITakmicar): Observable<Takmicar> {
    return this.apiService.post<Takmicar>('/takmicari', takmicar);
  }

  azurirajTakmicara(id: number, takmicar: ITakmicar): Observable<Takmicar> {
    return this.apiService.put<Takmicar>(`/takmicari/${id}`, takmicar);
  }

  obrisiTakmicara(id: number): Observable<void> {
    return this.apiService.delete<void>(`/takmicari/${id}`);
  }
}
