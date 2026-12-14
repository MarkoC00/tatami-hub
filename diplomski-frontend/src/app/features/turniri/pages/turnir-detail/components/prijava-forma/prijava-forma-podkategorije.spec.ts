import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PrijavaFormaComponent } from './prijava-forma.component';
import { AuthService } from '../../../../../../core/services/auth.service';
import { StatusTurnira, Turnir } from '../../../../../../core/models/turnir.model';
import { DostupneKategorije } from '../../../../../../core/models/dostupne-kategorije.model';

const DOSTUPNE: DostupneKategorije = {
  kate: [
    { id: 11, oznaka: 'C', naziv: 'Kate • Deca • C', apsolutno: false },
    { id: 12, oznaka: 'APS', naziv: 'Kate • Deca • APS', apsolutno: true },
  ],
  borbe: [
    { id: 21, oznaka: '-30', naziv: 'Borbe • Deca • M • -30', podrazumevana: true },
    { id: 22, oznaka: '-34', naziv: 'Borbe • Deca • M • -34', podrazumevana: false },
  ],
  ekipnoKate: [{ id: 31, oznaka: 'Ekipno', naziv: 'Ekipno kate • Deca', apsolutno: false }],
  ekipnoBorbe: [{ oznaka: 'Deca • M', naziv: 'Ekipno borbe • Deca • M' }],
};

/** Prijave na turniru: Marko je već u C kati. */
const PRIJAVE = [
  { id: 7, takmicarId: 1, tipPrijave: 'PojedinacneKate', ime: 'Marko', prezime: 'Petrović', kataKategorijaId: 11, kategorijaOznaka: 'C' },
];

async function pripremi(prijave: unknown[] = [], dostupne: DostupneKategorije | 'greska' = DOSTUPNE) {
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
      ? [{ id: 1, klubId: 3, ime: 'Marko', prezime: 'Petrović', tezina: 29 }]
      : prijave;
    r.flush({ stavke, ukupno: stavke.length, stranica: 1, velicinaStranice: 100 });
  }
  await fixture.whenStable();
  const el = fixture.nativeElement as HTMLElement;

  (el.querySelectorAll('.search-results li')[0] as HTMLElement).click();
  await fixture.whenStable();
  await new Promise((r) => setTimeout(r, 20));
  http.expectOne((r) => r.url.includes('eligibilne-kategorije')).flush(['PojedinacneKate', 'PojedinacneBorbe', 'EkipnoKate', 'EkipnoBorbe']);
  const req = http.expectOne((r) => r.url.includes('dostupne-kategorije'));
  if (dostupne === 'greska') req.flush('nema', { status: 404, statusText: 'Not Found' });
  else req.flush(dostupne);
  await fixture.whenStable();
  return { fixture, el, http };
}

/** Opcije (label sa input-om) iz grupe sa strane čekiranog tipa prijave. */
const pripremiSaGreskom = () => pripremi([], 'greska');

const opcije = (el: HTMLElement, grupa: string) =>
  [...el.querySelectorAll<HTMLLabelElement>(`fieldset[aria-label="${grupa}"] .pod-opcija`)];
const ulaz = (l: HTMLLabelElement) => l.querySelector('input')!;
const tekst = (l: HTMLLabelElement) => l.textContent!.replace('prijavljen', '').trim();

const dugmePrijavi = (el: HTMLElement) => el.querySelector<HTMLButtonElement>('.btn.btn-primary')!;

describe('PrijavaFormaComponent — izbor klase / kategorije sa strane', () => {
  it('posle čekiranja kata sa strane izlaze checkboxovi klasa, može više', async () => {
    const { fixture, el, http } = await pripremi();

    expect(opcije(el, 'Kata kategorije').length).toBe(0);
    el.querySelector<HTMLInputElement>('#kat-PojedinacneKate')!.click();
    await fixture.whenStable();

    const kate = opcije(el, 'Kata kategorije');
    expect(kate.map(tekst)).toEqual(['C', 'APS']);
    expect(kate.every((l) => ulaz(l).type === 'checkbox')).toBe(true);
    // Opcije su u istom redu kao checkbox tipa (sa strane).
    expect(kate[0].closest('.kategorija-red')!.querySelector('#kat-PojedinacneKate')).not.toBeNull();
    expect(dugmePrijavi(el).disabled).toBe(true);

    ulaz(kate[0]).click();
    ulaz(kate[1]).click();
    await fixture.whenStable();
    expect(kate.every((l) => ulaz(l).checked)).toBe(true);
    expect(dugmePrijavi(el).disabled).toBe(false);

    dugmePrijavi(el).click();
    const req = http.expectOne((r) => r.url.endsWith('/turniri/10/prijava'));
    expect(req.request.body).toEqual({ takmicarId: 1, tipoviPrijave: ['PojedinacneKate'], kataKategorijeIds: [11, 12] });
  });

  it('borbe: radio dugmad, predložena kategorija po težini, šalje se tačno jedna', async () => {
    const { fixture, el, http } = await pripremi();

    el.querySelector<HTMLInputElement>('#kat-PojedinacneBorbe')!.click();
    await fixture.whenStable();

    const borbe = opcije(el, 'Težinska kategorija');
    expect(borbe.map(tekst)).toEqual(['-30', '-34']);
    expect(ulaz(borbe[0]).type).toBe('radio');
    expect(ulaz(borbe[0]).checked).toBe(true);

    ulaz(borbe[1]).click();
    await fixture.whenStable();
    expect(ulaz(borbe[0]).checked).toBe(false);
    expect(ulaz(borbe[1]).checked).toBe(true);

    dugmePrijavi(el).click();
    const req = http.expectOne((r) => r.url.endsWith('/turniri/10/prijava'));
    expect(req.request.body).toEqual({ takmicarId: 1, tipoviPrijave: ['PojedinacneBorbe'], tezinskaKategorijaId: 22 });
  });

  it('ekipni nastupi: kata kategorija se bira, ekipne borbe prikazuju grupu', async () => {
    const { fixture, el, http } = await pripremi();

    el.querySelector<HTMLInputElement>('#kat-EkipnoKate')!.click();
    el.querySelector<HTMLInputElement>('#kat-EkipnoBorbe')!.click();
    await fixture.whenStable();

    const [ekipnaKata] = opcije(el, 'Ekipna kata kategorija');
    expect(tekst(ekipnaKata)).toBe('Ekipno kate • Deca');
    expect(ulaz(ekipnaKata).checked).toBe(true);
    const [ekipneBorbe] = opcije(el, 'Ekipne borbe kategorija');
    expect(tekst(ekipneBorbe)).toBe('Ekipno borbe • Deca • M');

    dugmePrijavi(el).click();
    const req = http.expectOne((r) => r.url.endsWith('/turniri/10/prijava'));
    expect(req.request.body).toEqual({ takmicarId: 1, tipoviPrijave: ['EkipnoKate', 'EkipnoBorbe'], ekipnaKataKategorijaId: 31 });
  });

  it('već prijavljena klasa je onemogućena, a preostala se bira sama', async () => {
    const { fixture, el } = await pripremi(PRIJAVE);

    const cb = el.querySelector<HTMLInputElement>('#kat-PojedinacneKate')!;
    expect(cb.disabled).toBe(false); // APS je još slobodna
    cb.click();
    await fixture.whenStable();

    const [c, aps] = opcije(el, 'Kata kategorije');
    expect(ulaz(c).disabled).toBe(true);
    expect(c.textContent).toContain('prijavljen');
    expect(ulaz(aps).checked).toBe(true);
    expect(dugmePrijavi(el).disabled).toBe(false);
  });

  it('greška pri učitavanju kategorija se prikazuje, prijava i dalje radi', async () => {
    TestBed.resetTestingModule();
    const { fixture, el } = await pripremiSaGreskom();
    expect(el.textContent).toContain('nisu mogle da se učitaju');
    el.querySelector<HTMLInputElement>('#kat-PojedinacneKate')!.click();
    await fixture.whenStable();
    expect(dugmePrijavi(el).disabled).toBe(false);
  });

  it('kartica prijavljenih prikazuje izabranu kategoriju', async () => {
    const { el } = await pripremi(PRIJAVE);
    expect(el.querySelector('.prijava-tip')!.textContent).toContain('Ind. Kate · C');
  });
});
