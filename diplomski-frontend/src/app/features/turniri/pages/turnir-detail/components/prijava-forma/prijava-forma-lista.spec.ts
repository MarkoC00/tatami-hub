import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { PrijavaFormaComponent } from './prijava-forma.component';
import { Takmicar } from '../../../../../../core/models/takmicar.model';

describe('PrijavaFormaComponent — lista takmičara ispod pretrage', () => {
  const takmicari = (n: number) =>
    Array.from({ length: n }, (_, i) => ({ id: i + 1, ime: i === 4 ? 'Marko' : `Ime${i + 1}`, prezime: `Prezime${i + 1}` }) as Takmicar);

  function napravi(n: number) {
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    const c = TestBed.runInInjectionContext(() => TestBed.createComponent(PrijavaFormaComponent).componentInstance);
    c.mojeTakmicari = takmicari(n);
    return c;
  }

  it('bez pretrage: svi takmičari kada ih je 20 ili manje', () => {
    const c = napravi(7);
    expect(c.filtriraniTakmicari().length).toBe(7);
    expect(c.ukupnoPronadjenih()).toBe(7);
  });

  it('bez pretrage: najviše 20 kada ih je više', () => {
    const c = napravi(35);
    expect(c.filtriraniTakmicari().map((t) => t.id)).toEqual(Array.from({ length: 20 }, (_, i) => i + 1));
    expect(c.ukupnoPronadjenih()).toBe(35);
  });

  it('pretraga radi kao i do sada', () => {
    const c = napravi(35);
    c.pretragaTakmicara = 'marko';
    expect(c.filtriraniTakmicari().map((t) => t.id)).toEqual([5]);
    c.pretragaTakmicara = 'prezime3';
    expect(c.filtriraniTakmicari().map((t) => t.id)).toEqual([3, 30, 31, 32, 33, 34, 35]);
  });
});
