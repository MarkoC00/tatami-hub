import { Injectable, effect, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from './auth.service';
import { TurnirService } from './turnir.service';
import { ToastService } from './toast.service';
import { StatusTurnira } from '../models/turnir.model';

/** Oznaka (deo tokena) prijave za koju je obaveštenje već prikazano. */
const KLJUC_OBAVESTENO = 'adminZahteviObavestenoZa';

/**
 * Kad se admin prijavi, proverava da li postoje zahtevi za turnir na čekanju
 * i prikazuje toast koji vodi na /admin?tab=zahtevi.
 * Obaveštenje se prikazuje jednom po prijavi (ne ponavlja se pri osvežavanju stranice).
 * Pokreće se ubrizgavanjem u MainLayoutComponent.
 */
@Injectable({ providedIn: 'root' })
export class AdminObavestenjaService {
  private auth = inject(AuthService);
  private turnirService = inject(TurnirService);
  private toast = inject(ToastService);
  private router = inject(Router);

  constructor() {
    effect(() => {
      if (this.auth.jeAdmin()) this.proveriZahteve();
    });
  }

  private proveriZahteve(): void {
    const oznaka = this.oznakaPrijave();
    if (!oznaka || localStorage.getItem(KLJUC_OBAVESTENO) === oznaka) return;
    localStorage.setItem(KLJUC_OBAVESTENO, oznaka);

    this.turnirService.getZahtevi().subscribe({
      next: (zahtevi) => {
        const broj = zahtevi.filter((z) => z.status === StatusTurnira.NaCekanju).length;
        if (broj === 0 || this.jeNaStraniciZahteva()) return;
        this.toast.show(porukaZahteva(broj), 'info', {
          trajanje: 10000,
          link: { putanja: '/admin', queryParams: { tab: 'zahtevi' } },
        });
      },
      error: () => {}, // bez obaveštenja ako provera ne uspe
    });
  }

  /** Kraj tokena je dovoljan da razlikuje prijave, a ne čuva ceo token još jednom. */
  private oznakaPrijave(): string | null {
    const token = this.auth.uzmiToken();
    return token ? token.slice(-16) : null;
  }

  private jeNaStraniciZahteva(): boolean {
    const url = this.router.parseUrl(this.router.url);
    const putanja = url.root.children['primary']?.segments.map((s) => s.path).join('/');
    return putanja === 'admin' && (url.queryParams['tab'] ?? 'zahtevi') === 'zahtevi';
  }
}

/** "Imate 1 zahtev …", "Imate 3 zahteva …", "Imate 21 zahtev …". */
export function porukaZahteva(broj: number): string {
  const jednina = broj % 10 === 1 && broj % 100 !== 11;
  return `Imate ${broj} ${jednina ? 'zahtev' : 'zahteva'} za turnir na čekanju.`;
}
