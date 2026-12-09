import { prikazKotizacije } from './kotizacija';

describe('prikazKotizacije', () => {
  it('obe valute', () => expect(prikazKotizacije(1500, 13)).toBe('1500 RSD / 13 EUR'));
  it('samo jedna valuta', () => {
    expect(prikazKotizacije(1500, 0)).toBe('1500 RSD');
    expect(prikazKotizacije(0, 13)).toBe('13 EUR');
  });
  it('bez iznosa vraća prazan tekst', () => {
    expect(prikazKotizacije(0, 0)).toBe('');
    expect(prikazKotizacije(null, undefined)).toBe('');
  });
});
