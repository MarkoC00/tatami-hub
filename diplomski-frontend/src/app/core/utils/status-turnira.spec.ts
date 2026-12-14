import { StatusTurnira } from '../models/turnir.model';
import { prikazStatusaTurnira, sortirajTurnireZaListu, vrstaStatusaTurnira } from './status-turnira';

describe('status-turnira', () => {
  const sada = new Date(2026, 11, 8, 12, 0, 0); // 08.12.2026. 12:00
  const pomeri = (minuta: number) => new Date(sada.getTime() + minuta * 60_000);
  const dana = (n: number) => pomeri(n * 24 * 60);

  const turnir = (izmene: Record<string, unknown> = {}) => ({
    status: StatusTurnira.Aktivan,
    datumPocetkaPrijave: dana(-10),
    datumZavrsetkaPrijave: dana(5),
    datumOdrzavanja: dana(20),
    duzinaTrajanja: 1,
    ...izmene,
  });

  it('kraj prijava u budućnosti → Prijave aktivne', () => {
    expect(vrstaStatusaTurnira(turnir({ datumZavrsetkaPrijave: pomeri(1) }), sada)).toBe('aktivne');
  });

  it('kraj prijava u prošlosti ili upravo sada → Prijave zatvorene', () => {
    expect(vrstaStatusaTurnira(turnir({ datumZavrsetkaPrijave: pomeri(-1) }), sada)).toBe('zatvorene');
    expect(vrstaStatusaTurnira(turnir({ datumZavrsetkaPrijave: sada }), sada)).toBe('zatvorene');
  });

  it('prijave još nisu počele → Prijave od [datum]', () => {
    const p = prikazStatusaTurnira(turnir({ datumPocetkaPrijave: new Date(2026, 11, 15, 9, 0) }), sada);
    expect(p.vrsta).toBe('uskoro');
    expect(p.oznaka).toBe('Prijave od 15.12.2026.');
  });

  it('status U toku ima prednost nad datumima prijava', () => {
    expect(vrstaStatusaTurnira(turnir({ status: StatusTurnira.UToku }), sada)).toBe('uToku');
  });

  it('status Završen iz baze → Turnir završen', () => {
    expect(vrstaStatusaTurnira(turnir({ status: StatusTurnira.Zavrsen }), sada)).toBe('zavrsen');
  });

  it('prošli su svi dani održavanja → Turnir završen, i bez statusa iz baze', () => {
    const t = turnir({ datumZavrsetkaPrijave: dana(-10), datumOdrzavanja: dana(-3), duzinaTrajanja: 2 });
    expect(vrstaStatusaTurnira(t, sada)).toBe('zavrsen');
  });

  it('turnir traje danas (poslednji dan) → nije još završen', () => {
    const t = turnir({ datumZavrsetkaPrijave: dana(-5), datumOdrzavanja: dana(-1), duzinaTrajanja: 2 });
    expect(vrstaStatusaTurnira(t, sada)).toBe('zatvorene');
  });

  it('radi i bez početka prijava / dužine (odgovor za prijavljene turnire)', () => {
    expect(
      vrstaStatusaTurnira({ datumZavrsetkaPrijave: dana(2), datumOdrzavanja: dana(10) }, sada),
    ).toBe('aktivne');
  });

  it('CSS klasa prati vrstu statusa', () => {
    expect(prikazStatusaTurnira(turnir(), sada).klasa).toBe('status-turnira status-turnira-aktivne');
  });

  describe('sortirajTurnireZaListu', () => {
    const t = (id: number, izmene: Record<string, unknown>) => ({ id, ...turnir(izmene) });
    const zatvorenDalji = t(1, { datumZavrsetkaPrijave: dana(-1), datumOdrzavanja: dana(10) });
    const zatvorenBlizi = t(2, { datumZavrsetkaPrijave: dana(-2), datumOdrzavanja: dana(3) });
    const uToku = t(3, { status: StatusTurnira.UToku, datumZavrsetkaPrijave: dana(-5), datumOdrzavanja: dana(0) });
    const aktivneDalji = t(4, { datumOdrzavanja: dana(40) });
    const aktivneBlizi = t(5, { datumOdrzavanja: dana(15) });
    const uskoro = t(6, { datumPocetkaPrijave: dana(3), datumZavrsetkaPrijave: dana(9), datumOdrzavanja: dana(30) });
    const zavrsenStariji = t(7, { datumZavrsetkaPrijave: dana(-60), datumOdrzavanja: dana(-50) });
    const zavrsenSkoriji = t(8, { status: StatusTurnira.Zavrsen, datumZavrsetkaPrijave: dana(-20), datumOdrzavanja: dana(-10) });

    it('redosled grupa: mogu da se pokrenu → aktivne → uskoro → završeni', () => {
      const ulaz = [zavrsenStariji, uskoro, aktivneDalji, zatvorenDalji, zavrsenSkoriji, uToku, aktivneBlizi, zatvorenBlizi];
      expect(sortirajTurnireZaListu(ulaz, sada).map((x) => x.id)).toEqual([3, 2, 1, 5, 4, 6, 8, 7]);
    });

    it('ne menja ulazni niz', () => {
      const ulaz = [zavrsenStariji, aktivneBlizi];
      sortirajTurnireZaListu(ulaz, sada);
      expect(ulaz.map((x) => x.id)).toEqual([7, 5]);
    });
  });
});
