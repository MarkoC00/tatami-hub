import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PrijavaFormaComponent } from './prijava-forma.component';
import { AuthService } from '../../../../../../core/services/auth.service';
import { StatusTurnira, Turnir } from '../../../../../../core/models/turnir.model';

describe('PrijavaFormaComponent — brisanje prijave pa ponovna prijava', () => {
  it('posle klika na × kategorija odmah može ponovo da se izabere', async () => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]), provideHttpClient(), provideHttpClientTesting(),
        { provide: AuthService, useValue: { isKlub: () => true, klubId: () => 3, jeAdmin: () => false, jePrijavljen: () => true } },
      ],
    });
    vi.spyOn(window, 'confirm').mockReturnValue(true);
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(PrijavaFormaComponent);
    fixture.componentRef.setInput('turnir', { id: 10, status: StatusTurnira.Aktivan } as Turnir);
    fixture.autoDetectChanges();
    await fixture.whenStable();

    const prijavaKate = { id: 7, takmicarId: 1, tipPrijave: 'PojedinacneKate', ime: 'Marko', prezime: 'Petrović' };
    for (const r of http.match(() => true)) {
      const stavke = r.request.url.includes('/takmicari') ? [{ id: 1, klubId: 3, ime: 'Marko', prezime: 'Petrović' }] : [prijavaKate];
      r.flush({ stavke, ukupno: stavke.length, stranica: 1, velicinaStranice: 100 });
    }
    await fixture.whenStable();
    const el = fixture.nativeElement as HTMLElement;

    // Izaberi takmičara → Ind. Kate je već prijavljen (zaključan)
    (el.querySelector('.search-results li') as HTMLElement).click();
    await fixture.whenStable();
    http.expectOne((r) => r.url.includes('eligibilne-kategorije')).flush(['PojedinacneKate', 'EkipnoKate']);
    http.expectOne((r) => r.url.includes('dostupne-kategorije')).flush({ kate: [], borbe: [] });
    await fixture.whenStable();
    expect(el.querySelector<HTMLInputElement>('#kat-PojedinacneKate')!.disabled).toBe(true);

    // Klik na × kod IND. KATE
    (el.querySelector('.prijava-del') as HTMLButtonElement).click();
    await fixture.whenStable();
    http.expectOne((r) => r.method === 'DELETE' && r.url.endsWith('/prijave/7')).flush(null);
    await fixture.whenStable();
    for (const r of http.match((r) => r.url.includes('/prijave?'))) {
      r.flush({ stavke: [], ukupno: 0, stranica: 1, velicinaStranice: 100 });
    }
    await fixture.whenStable();

    expect(el.querySelector('.prijava-item')).toBeNull();
    const kate = el.querySelector<HTMLInputElement>('#kat-PojedinacneKate')!;
    expect(kate.disabled).toBe(false);
    kate.click();
    await fixture.whenStable();
    expect(el.querySelector<HTMLButtonElement>('.btn.btn-primary')!.disabled).toBe(false);
  });
});
