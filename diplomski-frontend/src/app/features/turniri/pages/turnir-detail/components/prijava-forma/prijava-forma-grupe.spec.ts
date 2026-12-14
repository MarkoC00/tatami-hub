import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { PrijavaFormaComponent } from './prijava-forma.component';

describe('PrijavaFormaComponent — prijavljeni takmičari grupisani', () => {
  function napravi() {
    TestBed.configureTestingModule({ providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()] });
    return TestBed.runInInjectionContext(() => TestBed.createComponent(PrijavaFormaComponent).componentInstance);
  }

  it('jedna kartica po takmičaru, kategorije poređane, redosled prve prijave', () => {
    const c = napravi();
    c.prijave = [
      { id: 1, takmicarId: 5, tipPrijave: 'EkipnoBorbe', ime: 'Marko', prezime: 'Petrović' },
      { id: 2, takmicarId: 9, tipPrijave: 'PojedinacneKate', ime: 'Ana', prezime: 'Ilić' },
      { id: 3, takmicarId: 5, tipPrijave: 'PojedinacneKate', ime: 'Marko', prezime: 'Petrović' },
      { id: 4, takmicarId: 5, tipPrijave: 'PojedinacneBorbe', ime: 'Marko', prezime: 'Petrović' },
    ];
    const g = c.grupisanePrijave();
    expect(g.map((x) => x.takmicarId)).toEqual([5, 9]);
    expect(g[0].prijave.map((p) => p.tipPrijave)).toEqual(['PojedinacneKate', 'PojedinacneBorbe', 'EkipnoBorbe']);
    expect(g[0].prijave.map((p) => p.id)).toEqual([3, 4, 1]);
    expect(g[1].prijave.length).toBe(1);
  });

  it('bez prijava: prazno', () => expect(napravi().grupisanePrijave()).toEqual([]));
});
