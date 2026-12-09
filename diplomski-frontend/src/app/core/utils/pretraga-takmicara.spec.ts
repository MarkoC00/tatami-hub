import { filtrirajTakmicare } from './pretraga-takmicara';

describe('pretraga-takmicara', () => {
  const takmicari = [
    { id: 1, ime: 'Marko', prezime: 'Petrović' },
    { id: 2, ime: 'Marija', prezime: 'Jovanović' },
    { id: 3, ime: 'Đorđe', prezime: 'Marković' },
    { id: 4, ime: 'Ana', prezime: 'Šarić' },
  ];
  const ids = (termin: string) => filtrirajTakmicare(takmicari, termin).map((t) => t.id);

  it('prazan unos vraća sve', () => {
    expect(ids('')).toEqual([1, 2, 3, 4]);
    expect(ids('  ')).toEqual([1, 2, 3, 4]);
  });

  it('samo ime, samo prezime ili deo reči', () => {
    expect(ids('ana')).toEqual([4]);
    expect(ids('jovanovic')).toEqual([2]);
    expect(ids('mar')).toEqual([1, 2, 3]);
  });

  it('ime i prezime bilo kojim redosledom', () => {
    expect(ids('marko petrović')).toEqual([1]);
    expect(ids('petrovic marko')).toEqual([1]);
    expect(ids('marko jovanovic')).toEqual([]);
  });

  it('ne razlikuje kvačice ni velika slova', () => {
    expect(ids('DORDE')).toEqual([3]);
    expect(ids('djordje markovic')).toEqual([3]);
    expect(ids('saric')).toEqual([4]);
  });

  it('nema rezultata', () => expect(ids('xyz')).toEqual([]));
});
