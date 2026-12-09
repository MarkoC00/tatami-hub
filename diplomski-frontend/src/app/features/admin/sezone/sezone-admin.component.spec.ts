import { ComponentFixture, TestBed } from '@angular/core/testing';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { SezonaService } from '../../../core/services/sezona.service';
import { ToastService } from '../../../core/services/toast.service';
import {
  Disciplina,
  ISezonaKonfiguracija,
  Klasa,
  Pol,
  TipTakmicenja,
} from '../../../core/models/sezona.model';
import { SezoneAdminComponent } from './sezone-admin.component';

function napraviKonfig(): ISezonaKonfiguracija {
  return {
    sezona: { id: 1, naziv: '2025/2026', aktivna: true },
    uzrasneKategorije: [
      { id: 10, sezonaId: 1, naziv: 'Pioniri 2015', disciplina: Disciplina.Borbe, godisteMin: 2015, godisteMax: 2016, redosled: 3, templateId: 7 },
      { id: 11, sezonaId: 1, naziv: 'Kadeti', disciplina: Disciplina.Kate, godisteMin: 2009, godisteMax: 2010, redosled: 5 },
    ],
    tezinskeKategorije: [
      { id: 20, sezonaId: 1, uzrasnaKategorijaId: 10, pol: Pol.muski, tipTakmicenja: TipTakmicenja.Prvenstvo, klasa: null, oznaka: '-30', granicaDo: 30, redosled: 2 },
    ],
    kataKategorije: [
      { id: 30, sezonaId: 1, uzrasnaKategorijaId: 11, tipTakmicenja: TipTakmicenja.Kup, apsolutno: false, ekipno: false, oznaka: 'B klasa', redosled: 1, klase: [Klasa.B] },
    ],
  };
}

describe('SezoneAdminComponent — izmena kategorija u tabeli', () => {
  let fixture: ComponentFixture<SezoneAdminComponent>;
  let c: SezoneAdminComponent;
  const servis = {
    uzmiSezone: vi.fn(),
    uzmiKonfiguraciju: vi.fn(),
    azurirajUzrasnu: vi.fn(),
    azurirajTezinsku: vi.fn(),
    azurirajKata: vi.fn(),
  };
  const toast = { show: vi.fn() };

  beforeEach(async () => {
    vi.clearAllMocks();
    servis.uzmiSezone.mockReturnValue(of([{ id: 1, naziv: '2025/2026', aktivna: true }]));
    servis.uzmiKonfiguraciju.mockImplementation(() => of(napraviKonfig()));
    servis.azurirajUzrasnu.mockReturnValue(of({}));
    servis.azurirajTezinsku.mockReturnValue(of({}));
    servis.azurirajKata.mockReturnValue(of({}));

    await TestBed.configureTestingModule({
      imports: [SezoneAdminComponent],
      providers: [
        { provide: SezonaService, useValue: servis },
        { provide: ToastService, useValue: toast },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(SezoneAdminComponent);
    c = fixture.componentInstance;
    fixture.detectChanges();
  });

  const uzrasna = () => c.konfig!.uzrasneKategorije[0];
  const traka = () => fixture.nativeElement.querySelector('.izmene-traka') as HTMLElement | null;

  it('klik na naziv otvara input; bez izmene se zatvara i nema trake', () => {
    const celija = fixture.nativeElement.querySelector('td.celija') as HTMLElement;
    celija.click();
    fixture.detectChanges();
    expect(celija.querySelector('input')).not.toBeNull();

    c.zavrsiIzmenu();
    fixture.detectChanges();
    expect(c.izmeneUzrasne.size).toBe(0);
    expect(traka()).toBeNull();
  });

  it('izmena naziva prikazuje traku sa dugmadima', () => {
    c.zapocniIzmenu('uzrasne', uzrasna(), 'naziv');
    c.izmeneUzrasne.get(10)!.naziv = 'Pioniri 2016';
    c.zavrsiIzmenu();
    fixture.componentRef.changeDetectorRef.markForCheck();
    fixture.detectChanges();

    expect(c.brojIzmena).toBe(1);
    expect(traka()?.textContent).toContain('1 nesačuvana izmena');
    expect(traka()?.textContent).toContain('Sačuvaj izmene');
    expect(traka()?.textContent).toContain('Poništi izmene');
    // izmenjena ćelija ostaje input
    expect(c.prikaziInput('uzrasne', uzrasna(), 'naziv')).toBe(true);
  });

  it('Poništi vraća sve na staro', () => {
    c.zapocniIzmenu('uzrasne', uzrasna(), 'naziv');
    c.izmeneUzrasne.get(10)!.naziv = 'Pioniri 2016';
    c.ponistiIzmene();
    expect(c.brojIzmena).toBe(0);
    expect(uzrasna().naziv).toBe('Pioniri 2015');
  });

  it('Escape vraća sačuvanu vrednost ćelije', () => {
    c.zapocniIzmenu('uzrasne', uzrasna(), 'godista');
    c.izmeneUzrasne.get(10)!.godisteMin = 2014;
    c.naTasterUCeliji(new KeyboardEvent('keydown', { key: 'Escape' }), 'uzrasne', uzrasna(), 'godista');
    expect(c.brojIzmena).toBe(0);
  });

  it('Sačuvaj šalje ceo red (redosled i template ostaju) i osvežava podatke', () => {
    c.zapocniIzmenu('uzrasne', uzrasna(), 'naziv');
    c.izmeneUzrasne.get(10)!.naziv = '  Pioniri 2016 ';
    c.zapocniIzmenu('tezinske', c.konfig!.tezinskeKategorije[0], 'oznaka');
    c.izmeneTezinske.get(20)!.oznaka = '-32';
    c.sacuvajIzmene();

    expect(servis.azurirajUzrasnu).toHaveBeenCalledWith(
      10,
      expect.objectContaining({ naziv: 'Pioniri 2016', redosled: 3, templateId: 7, godisteMin: 2015 }),
    );
    expect(servis.azurirajTezinsku).toHaveBeenCalledWith(20, expect.objectContaining({ oznaka: '-32', redosled: 2 }));
    expect(servis.uzmiKonfiguraciju).toHaveBeenCalledTimes(2);
    expect(c.brojIzmena).toBe(0);
    expect(toast.show).toHaveBeenCalledWith('Izmene su sačuvane (2).', 'success');
  });

  it('neuspešan red ostaje u izmeni, uspešni se brišu', () => {
    servis.azurirajKata.mockReturnValue(throwError(() => ({ status: 400 })));
    c.zapocniIzmenu('uzrasne', uzrasna(), 'naziv');
    c.izmeneUzrasne.get(10)!.naziv = 'Pioniri 2016';
    c.zapocniIzmenu('kata', c.konfig!.kataKategorije[0], 'ekipno');
    c.izmeneKata.get(30)!.ekipno = true;
    c.sacuvajIzmene();

    expect(c.izmeneUzrasne.size).toBe(0);
    expect(c.izmeneKata.has(30)).toBe(true);
    expect(toast.show).toHaveBeenCalledWith(expect.stringContaining('Nije sačuvano 1 od 2'), 'error');
  });

  it('validacija: godište "od" veće od "do" blokira čuvanje', () => {
    c.zapocniIzmenu('uzrasne', uzrasna(), 'godista');
    c.izmeneUzrasne.get(10)!.godisteMin = 2018;
    expect(c.prvaGreskaIzmena).toContain('ne sme biti veće');
    c.sacuvajIzmene();
    expect(servis.azurirajUzrasnu).not.toHaveBeenCalled();
  });

  it('validacija: prazan naziv, nečetvorocifreno godište, kg <= 0, kata bez klasa i APS', () => {
    const u = { ...uzrasna(), naziv: ' ', godisteMin: 15 };
    expect(c.greskaPolja('uzrasne', u, 'naziv')).toBe('Naziv je obavezan.');
    expect(c.greskaPolja('uzrasne', u, 'godista')).toContain('četvorocifren');
    const t = { ...c.konfig!.tezinskeKategorije[0], granicaDo: 0, oznaka: '' };
    expect(c.greskaPolja('tezinske', t, 'granica')).toContain('veća od 0');
    expect(c.greskaPolja('tezinske', t, 'oznaka')).toBe('Oznaka je obavezna.');
    const k = { ...c.konfig!.kataKategorije[0], klase: [] as Klasa[] };
    expect(c.greskaPolja('kata', k, 'klase')).toContain('bar jednu klasu');
    expect(c.greskaPolja('kata', { ...k, apsolutno: true }, 'klase')).toBeNull();
  });

  it('kata klase: redosled klasa ne pravi lažnu izmenu', () => {
    const kat = c.konfig!.kataKategorije[0];
    c.zapocniIzmenu('kata', kat, 'klase');
    const n = c.izmeneKata.get(30)!;
    c.preklopiKlasuNacrta(n, Klasa.C);
    expect(c.razlikujeSe('kata', kat, 'klase')).toBe(true);
    c.preklopiKlasuNacrta(n, Klasa.C);
    expect(c.razlikujeSe('kata', kat, 'klase')).toBe(false);
  });

  it('srpska množina u traci', () => {
    const tekst = (n: number) => {
      vi.spyOn(c, 'brojIzmena', 'get').mockReturnValue(n);
      return c.tekstBrojaIzmena;
    };
    expect(tekst(1)).toBe('1 nesačuvana izmena');
    expect(tekst(3)).toBe('3 nesačuvane izmene');
    expect(tekst(5)).toBe('5 nesačuvanih izmena');
    expect(tekst(12)).toBe('12 nesačuvanih izmena');
    expect(tekst(21)).toBe('21 nesačuvana izmena');
  });
});
