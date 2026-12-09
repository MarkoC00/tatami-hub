import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { AdminComponent } from './admin.component';
import { TipTakmicenja } from '../../core/models/turnir.model';

describe('AdminComponent — Informacije o zahtevu', () => {
  function napravi(): AdminComponent {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    return TestBed.runInInjectionContext(() => TestBed.createComponent(AdminComponent).componentInstance);
  }

  it('prebaciInformacije otvara i zatvara karticu, nezavisno za svaki zahtev', () => {
    const c = napravi();
    expect(c.jeProsiren(1)).toBe(false);
    c.prebaciInformacije(1);
    c.prebaciInformacije(2);
    expect(c.jeProsiren(1)).toBe(true);
    expect(c.jeProsiren(2)).toBe(true);
    c.prebaciInformacije(1);
    expect(c.jeProsiren(1)).toBe(false);
    expect(c.jeProsiren(2)).toBe(true);
  });

  it('kartice klubova se otvaraju nezavisno od zahteva', () => {
    const c = napravi();
    c.prebaciInformacijeKluba(1);
    expect(c.jeKlubProsiren(1)).toBe(true);
    expect(c.jeProsiren(1)).toBe(false);
    c.prebaciInformacijeKluba(1);
    expect(c.jeKlubProsiren(1)).toBe(false);
  });

  it('turniriKluba: samo turniri tog kluba, bez duplikata, najnoviji prvi', () => {
    const c = napravi();
    c.zahtevi = [
      { id: 1, podnosilacKlubId: 5, datumOdrzavanja: '2027-01-10' },
      { id: 2, podnosilacKlubId: 6, datumOdrzavanja: '2027-02-10' },
      { id: 3, podnosilacKlubId: 5, datumOdrzavanja: '2027-05-10' },
      { id: 1, podnosilacKlubId: 5, datumOdrzavanja: '2027-01-10' },
    ] as any;
    expect(c.turniriKluba(5).map(t => t.id)).toEqual([3, 1]);
    expect(c.turniriKluba(7)).toEqual([]);
  });

  it('oznake tipa takmičenja i trajanja', () => {
    const c = napravi();
    expect(c.oznakaTipaTakmicenja(TipTakmicenja.Pozivni)).toBe('Pozivni turnir');
    expect(c.oznakaTipaTakmicenja(undefined)).toBe('—');
    expect(c.oznakaTrajanja(1)).toBe('1 dan');
    expect(c.oznakaTrajanja(2)).toBe('2 dana');
    expect(c.oznakaTrajanja(21)).toBe('21 dan');
    expect(c.oznakaTrajanja(11)).toBe('11 dana');
  });
});
