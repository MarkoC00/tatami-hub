import { FormControl, Validators } from '@angular/forms';
import { balkanskiTelefon, porukaTelefona } from './telefon.validator';

describe('telefon.validator', () => {
  describe('balkanskiTelefon', () => {
    const v = balkanskiTelefon();
    const poruka = (x: string) => v(new FormControl(x))?.['telefon']?.poruka as string | undefined;

    it.each([
      '',
      '+381 64 1234567',
      '+381641234567',
      '00381 11 123-4567',
      '064/123-4567',
      '011 1234567',
      '+382 67 123 456',
      '+383 44 123 456',
      '+385 91 234 5678',
      '+386 41 123 456',
      '+387 61 123 456',
      '+389 70 123 456',
      '+355 69 123 4567',
      '+359 88 123 4567',
      '+40 721 234 567',
    ])('prolazi za "%s"', (broj) => expect(v(new FormControl(broj))).toBeNull());

    it('slova', () => expect(poruka('064abc')).toContain('samo cifre'));
    it('+ u sredini', () => expect(poruka('064+123')).toContain('samo na početku'));
    it('nedovršen pozivni', () => expect(poruka('+38')).toContain('ceo pozivni broj'));
    it('nepoznat pozivni (Grčka)', () =>
      expect(poruka('+30 69 1234 5678')).toContain('Nepoznat pozivni'));
    it('0 posle pozivnog', () => expect(poruka('+381 064 123456')).toContain('izostavite 0'));
    it('prekratak sa pozivnim', () =>
      expect(poruka('+381 64 12345')).toContain('Srbiju (+381) mora imati 8–9'));
    it('predugačak za Crnu Goru', () =>
      expect(poruka('+382 67 123 4567')).toContain('Crnu Goru (+382) mora imati 8'));
    it('prekratak bez pozivnog', () => expect(poruka('064 123')).toContain('9–10 cifara'));
    it('bez 0 i bez pozivnog', () => expect(poruka('641234567')).toContain('mora početi'));
  });

  describe('porukaTelefona', () => {
    it('null dok polje nije dirnuto', () => {
      const c = new FormControl('abc', [Validators.required, balkanskiTelefon()]);
      expect(porukaTelefona(c)).toBeNull();
    });
    it('poruka čim korisnik kuca (dirty)', () => {
      const c = new FormControl('abc', [Validators.required, balkanskiTelefon()]);
      c.markAsDirty();
      expect(porukaTelefona(c)).toContain('samo cifre');
    });
    it('prilagođena poruka za obavezno polje', () => {
      const c = new FormControl('', [Validators.required, balkanskiTelefon()]);
      c.markAsTouched();
      expect(porukaTelefona(c, 'Broj telefona je obavezan.')).toBe('Broj telefona je obavezan.');
    });
    it('null za ispravan broj', () => {
      const c = new FormControl('064 1234567', [Validators.required, balkanskiTelefon()]);
      c.markAsDirty();
      expect(porukaTelefona(c)).toBeNull();
    });
  });
});
