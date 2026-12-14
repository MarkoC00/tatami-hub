import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PrijavaFormaComponent } from './prijava-forma.component';
import { AuthService } from '../../../../../../core/services/auth.service';
import { StatusTurnira, Turnir } from '../../../../../../core/models/turnir.model';

describe('PrijavaFormaComponent — klik, automatsko osvežavanje', () => {
  it('kategorije se pojave i mogu da se štikliraju', async () => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]), provideHttpClient(), provideHttpClientTesting(),
        { provide: AuthService, useValue: { isKlub: () => true, klubId: () => 3, jeAdmin: () => false, jePrijavljen: () => true } },
      ],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(PrijavaFormaComponent);
    fixture.componentRef.setInput('turnir', { id: 10, status: StatusTurnira.Aktivan } as Turnir);
    fixture.autoDetectChanges();
    await fixture.whenStable();

    for (const r of http.match(() => true)) {
      const stavke = r.request.url.includes('/takmicari')
        ? [{ id: 1, klubId: 3, ime: 'Marko', prezime: 'Petrović', tezina: 40 }, { id: 2, klubId: 3, ime: 'Ana', prezime: 'Ilić', tezina: null }]
        : [{ id: 7, takmicarId: 2, tipPrijave: 'PojedinacneKate', ime: 'Ana', prezime: 'Ilić' }];
      r.flush({ stavke, ukupno: stavke.length, stranica: 1, velicinaStranice: 100 });
    }
    await fixture.whenStable();
    const el = fixture.nativeElement as HTMLElement;

    (el.querySelectorAll('.search-results li')[0] as HTMLElement).click();
    await fixture.whenStable();
    expect(el.textContent).toContain('Učitavanje...');

    await new Promise((r) => setTimeout(r, 20));
    http.expectOne((r) => r.url.includes('eligibilne-kategorije')).flush(['PojedinacneKate', 'EkipnoKate']);
    http.expectOne((r) => r.url.includes('dostupne-kategorije')).flush({ kate: [], borbe: [] });
    await fixture.whenStable();

    expect(el.textContent).not.toContain('Učitavanje...');
    const cb = el.querySelector<HTMLInputElement>('#kat-PojedinacneKate')!;
    expect(cb.disabled).toBe(false);
    cb.click();
    await fixture.whenStable();
    expect(cb.checked).toBe(true);
    expect(el.querySelector<HTMLButtonElement>('.btn.btn-primary')!.disabled).toBe(false);
  });
});
