import { TestBed } from '@angular/core/testing';
import { signal } from '@angular/core';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { AdminObavestenjaService, porukaZahteva } from './admin-obavestenja.service';
import { AuthService } from './auth.service';
import { TurnirService } from './turnir.service';
import { ToastService } from './toast.service';
import { StatusTurnira } from '../models/turnir.model';

describe('AdminObavestenjaService', () => {
  const jeAdmin = signal(false);
  let token = 'token-prijave-AAAAAAAAAAAAAAAA';
  const auth = { jeAdmin, uzmiToken: () => token };
  const turnirService = { getZahtevi: vi.fn() };
  const toast = { show: vi.fn() };

  const zahtevi = (...statusi: StatusTurnira[]) => statusi.map((status, i) => ({ id: i + 1, status }));

  function napravi(url = '/') {
    TestBed.resetTestingModule();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: auth },
        { provide: TurnirService, useValue: turnirService },
        { provide: ToastService, useValue: toast },
      ],
    });
    const r = TestBed.inject(Router);
    vi.spyOn(r, 'url', 'get').mockReturnValue(url);
    const servis = TestBed.inject(AdminObavestenjaService);
    TestBed.tick();
    return servis;
  }

  beforeEach(() => {
    vi.clearAllMocks();
    localStorage.clear();
    jeAdmin.set(false);
    token = 'token-prijave-AAAAAAAAAAAAAAAA';
    turnirService.getZahtevi.mockReturnValue(
      of(zahtevi(StatusTurnira.NaCekanju, StatusTurnira.NaCekanju, StatusTurnira.Odbijen, StatusTurnira.NaCekanju)),
    );
  });

  it('ne proverava ništa dok korisnik nije admin', () => {
    napravi();
    expect(turnirService.getZahtevi).not.toHaveBeenCalled();
  });

  it('admin sa zahtevima na čekanju dobija toast sa linkom', () => {
    jeAdmin.set(true);
    napravi();
    expect(toast.show).toHaveBeenCalledWith('Imate 3 zahteva za turnir na čekanju.', 'info', {
      trajanje: 10000,
      link: { putanja: '/admin', queryParams: { tab: 'zahtevi' } },
    });
  });

  it('bez zahteva na čekanju nema toasta', () => {
    turnirService.getZahtevi.mockReturnValue(of(zahtevi(StatusTurnira.Odbijen)));
    jeAdmin.set(true);
    napravi();
    expect(toast.show).not.toHaveBeenCalled();
  });

  it('jednom po prijavi: osvežavanje (ista prijava) ne prikazuje ponovo, nova prijava prikazuje', () => {
    jeAdmin.set(true);
    napravi();
    napravi(); // kao osvežavanje stranice
    expect(toast.show).toHaveBeenCalledTimes(1);

    token = 'token-prijave-BBBBBBBBBBBBBBBB'; // nova prijava
    napravi();
    expect(toast.show).toHaveBeenCalledTimes(2);
  });

  it('ne prikazuje toast ako je admin već na tabu zahteva', () => {
    jeAdmin.set(true);
    napravi('/admin?tab=zahtevi');
    expect(toast.show).not.toHaveBeenCalled();
  });

  it('greška pri proveri ne prikazuje ništa', () => {
    turnirService.getZahtevi.mockReturnValue(throwError(() => new Error('500')));
    jeAdmin.set(true);
    napravi();
    expect(toast.show).not.toHaveBeenCalled();
  });

  it('množina poruke', () => {
    expect(porukaZahteva(1)).toBe('Imate 1 zahtev za turnir na čekanju.');
    expect(porukaZahteva(4)).toBe('Imate 4 zahteva za turnir na čekanju.');
    expect(porukaZahteva(11)).toBe('Imate 11 zahteva za turnir na čekanju.');
    expect(porukaZahteva(21)).toBe('Imate 21 zahtev za turnir na čekanju.');
  });
});
