import { Injectable } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';

@Injectable({ providedIn: 'root' })
export class GreskaService {
  izvuciPoruku(err: unknown, podrazumevana = 'Došlo je do greške'): string {
    if (err instanceof HttpErrorResponse) {
      const tela = err.error;
      if (typeof tela === 'string' && tela.trim()) return tela;
      if (tela && typeof tela === 'object') {
        const m = (tela as { message?: unknown }).message;
        if (typeof m === 'string' && m.trim()) return m;
        const t = (tela as { title?: unknown }).title;
        if (typeof t === 'string' && t.trim()) return t;
      }
      if (err.message && err.status > 0) return err.message;
    }
    if (err && typeof err === 'object') {
      const e = (err as { error?: unknown }).error;
      if (typeof e === 'string' && e.trim()) return e;
    }
    return podrazumevana;
  }
}
