import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TurnirService } from './turnir.service';

describe('TurnirService.ucitajSveTurnire', () => {
  let servis: TurnirService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    servis = TestBed.inject(TurnirService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  const turniri = (od: number, broj: number) => Array.from({ length: broj }, (_, i) => ({ id: od + i }));
  const zahtev = (strana: number) =>
    http.expectOne((r) => r.url.endsWith(`/turniri?stranica=${strana}&velicinaStranice=100`));

  it('učitava sve strane kada ima više od 100 turnira', () => {
    servis.ucitajSveTurnire();
    expect(servis.ucitavanje()).toBe(true);

    zahtev(1).flush({ stavke: turniri(1, 100), ukupno: 230, stranica: 1, velicinaStranice: 100 });
    zahtev(2).flush({ stavke: turniri(101, 100), ukupno: 230, stranica: 2, velicinaStranice: 100 });
    zahtev(3).flush({ stavke: turniri(201, 30), ukupno: 230, stranica: 3, velicinaStranice: 100 });

    expect(servis.turniri().length).toBe(230);
    expect(servis.turniri()[229].id).toBe(230);
    expect(servis.ucitavanje()).toBe(false);
  });

  it('jedan zahtev kada staju na jednu stranu', () => {
    servis.ucitajSveTurnire();
    zahtev(1).flush({ stavke: turniri(1, 12), ukupno: 12, stranica: 1, velicinaStranice: 100 });
    expect(servis.turniri().length).toBe(12);
    expect(servis.ucitavanje()).toBe(false);
  });

  it('greška gasi učitavanje', () => {
    servis.ucitajSveTurnire();
    zahtev(1).flush(null, { status: 500, statusText: 'Greška' });
    expect(servis.ucitavanje()).toBe(false);
  });
});
