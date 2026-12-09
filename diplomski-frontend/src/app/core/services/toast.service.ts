import { Injectable, signal } from '@angular/core';
import { Params } from '@angular/router';

/** Stranica na koju vodi klik na toast. */
export interface LinkToasta {
  putanja: string;
  queryParams?: Params;
}

export interface Toast {
  id: number;
  type: 'success' | 'error' | 'info';
  message: string;
  /** Ako postoji, klik na toast vodi na ovu stranicu (inače ga samo zatvara). */
  link?: LinkToasta;
}

export interface OpcijeToasta {
  /** Koliko dugo je toast vidljiv, u milisekundama (podrazumevano 4000). */
  trajanje?: number;
  link?: LinkToasta;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private _toasts = signal<Toast[]>([]);
  readonly toasts = this._toasts.asReadonly();
  private sledeciId = 0;

  /** Treći parametar može biti trajanje (ms) ili opcije sa trajanjem i linkom. */
  show(message: string, type: Toast['type'] = 'info', opcije: number | OpcijeToasta = 4000): void {
    const { trajanje = 4000, link } = typeof opcije === 'number' ? { trajanje: opcije } : opcije;
    const id = Date.now() * 1000 + (this.sledeciId++ % 1000);
    this._toasts.update(list => [...list, { id, type, message, link }]);
    setTimeout(() => this.dismiss(id), trajanje);
  }

  dismiss(id: number): void {
    this._toasts.update(list => list.filter(t => t.id !== id));
  }
}
