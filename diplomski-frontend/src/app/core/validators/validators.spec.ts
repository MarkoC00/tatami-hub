import { FormControl, FormGroup } from '@angular/forms';
import { SrpskiValidatori } from './validators';

describe('SrpskiValidatori', () => {

  describe('pocetnoVelikoSlovo', () => {
    const v = SrpskiValidatori.pocetnoVelikoSlovo();

    it('prolazi za prazno', () => expect(v(new FormControl(''))).toBeNull());
    it('prolazi za "Beograd"', () => expect(v(new FormControl('Beograd'))).toBeNull());
    it('prolazi za srpska slova "Čačak"', () => expect(v(new FormControl('Čačak'))).toBeNull());
    it('greška za "beograd"', () => expect(v(new FormControl('beograd'))).toEqual({ pocetnoVelikoSlovo: true }));
    it('greška za "1Beograd"', () => expect(v(new FormControl('1Beograd'))).toEqual({ pocetnoVelikoSlovo: true }));
  });

  describe('samoSlova', () => {
    const v = SrpskiValidatori.samoSlova();

    it('prolazi za prazno', () => expect(v(new FormControl(''))).toBeNull());
    it('prolazi za "Beograd"', () => expect(v(new FormControl('Beograd'))).toBeNull());
    it('prolazi za "Novi Sad"', () => expect(v(new FormControl('Novi Sad'))).toBeNull());
    it('prolazi za "Šabac-grad"', () => expect(v(new FormControl('Šabac-grad'))).toBeNull());
    it('greška za "Beograd1"', () => expect(v(new FormControl('Beograd1'))).toEqual({ samoSlova: true }));
    it('greška za "Grad@"', () => expect(v(new FormControl('Grad@'))).toEqual({ samoSlova: true }));
  });

  describe('maxDveDecimale', () => {
    const v = SrpskiValidatori.maxDveDecimale();

    it('prolazi za null', () => expect(v(new FormControl(null))).toBeNull());
    it('prolazi za ""', () => expect(v(new FormControl(''))).toBeNull());
    it('prolazi za 75', () => expect(v(new FormControl(75))).toBeNull());
    it('prolazi za "75.5"', () => expect(v(new FormControl('75.5'))).toBeNull());
    it('prolazi za "75.50"', () => expect(v(new FormControl('75.50'))).toBeNull());
    it('greška za "75.555"', () => expect(v(new FormControl('75.555'))).toEqual({ maxDveDecimale: true }));
  });

  describe('pocetakPreKraja', () => {
    function napraviGrupu(pocetak: string, kraj: string) {
      const g = new FormGroup({
        pocetak: new FormControl(pocetak, [SrpskiValidatori.pocetakPreKraja('kraj')]),
        kraj: new FormControl(kraj),
      });
      g.get('pocetak')!.updateValueAndValidity();
      return g;
    }

    it('prolazi za prazne vrednosti', () => {
      const g = napraviGrupu('', '2026-12-01T10:00');
      expect(g.get('pocetak')!.errors).toBeNull();
    });

    it('prolazi kada je pocetak pre kraja', () => {
      const g = napraviGrupu('2026-10-01T10:00', '2026-12-01T10:00');
      expect(g.get('pocetak')!.errors).toBeNull();
    });

    it('greška kada je pocetak posle kraja', () => {
      const g = napraviGrupu('2026-12-02T10:00', '2026-12-01T10:00');
      expect(g.get('pocetak')!.errors).toEqual({ pocetakPreKraja: true });
    });
  });

  describe('opsegGodina', () => {
    const v = SrpskiValidatori.opsegGodina(3, 80);
    /** Lokalni datum pomeren za zadati broj godina i dana, u formatu yyyy-mm-dd. */
    const datumPre = (godina: number, dana = 0) => {
      const d = new Date();
      d.setFullYear(d.getFullYear() - godina);
      d.setDate(d.getDate() + dana);
      return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`;
    };

    it('prolazi za prazno', () => expect(v(new FormControl(''))).toBeNull());

    it('prolazi za tačno 3 godine', () => expect(v(new FormControl(datumPre(3)))).toBeNull());

    it('greška za dan pre 3. rođendana', () => {
      expect(v(new FormControl(datumPre(3, 1)))).toEqual({ premlad: { min: 3 } });
    });

    it('datum u budućnosti nije validan', () => {
      expect(v(new FormControl(datumPre(0, 1)))).toEqual({ datumNevalidan: true });
      expect(v(new FormControl(datumPre(-5)))).toEqual({ datumNevalidan: true });
    });

    it('godina sa više od 4 cifre nije validna', () => {
      expect(v(new FormControl('20155-05-01'))).toEqual({ datumNevalidan: true });
      expect(v(new FormControl('275760-01-01'))).toEqual({ datumNevalidan: true });
    });

    it('nepostojeći datum nije validan', () => {
      expect(v(new FormControl('2015-02-30'))).toEqual({ datumNevalidan: true });
    });

    it('prolazi za osobu u opsegu', () => {
      const datumRodjenja = new Date();
      datumRodjenja.setFullYear(datumRodjenja.getFullYear() - 20);
      expect(v(new FormControl(datumRodjenja.toISOString().split('T')[0]))).toBeNull();
    });
  });
});
