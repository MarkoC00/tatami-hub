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

  describe('telefon', () => {
    const v = SrpskiValidatori.telefon();

    it('prolazi za prazno', () => expect(v(new FormControl(''))).toBeNull());
    it('prolazi za "+381641234567"', () => expect(v(new FormControl('+381641234567'))).toBeNull());
    it('prolazi za "0641234567"', () => expect(v(new FormControl('0641234567'))).toBeNull());
    it('greška za "123456"', () => expect(v(new FormControl('123456'))).toEqual({ telefon: true }));
    it('greška za "+38264"', () => expect(v(new FormControl('+38264'))).toEqual({ telefon: true }));
    it('greška za "abc"', () => expect(v(new FormControl('abc'))).toEqual({ telefon: true }));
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
    const v = SrpskiValidatori.opsegGodina(5, 80);

    it('prolazi za prazno', () => expect(v(new FormControl(''))).toBeNull());

    it('greška za previše mladu osobu', () => {
      const datumRodjenja = new Date();
      datumRodjenja.setFullYear(datumRodjenja.getFullYear() - 3);
      const result = v(new FormControl(datumRodjenja.toISOString().split('T')[0]));
      expect(result).toEqual({ premlad: { min: 5 } });
    });

    it('prolazi za osobu u opsegu', () => {
      const datumRodjenja = new Date();
      datumRodjenja.setFullYear(datumRodjenja.getFullYear() - 20);
      expect(v(new FormControl(datumRodjenja.toISOString().split('T')[0]))).toBeNull();
    });
  });
});
