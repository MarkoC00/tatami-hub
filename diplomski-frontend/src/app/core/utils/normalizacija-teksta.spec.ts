import { normalizujTekst, reciPretrage, recUPoljima, varijanteTeksta } from './normalizacija-teksta';

describe('normalizacija-teksta', () => {
  it('normalizujTekst skida kvačice i velika slova', () => {
    expect(normalizujTekst('  Đurđevo ČŠŽ ')).toBe('djurdjevo csz');
  });

  it('reciPretrage deli na reči', () => {
    expect(reciPretrage('  Marko   PETROVIĆ ')).toEqual(['marko', 'petrovic']);
    expect(reciPretrage('   ')).toEqual([]);
  });

  it('varijanteTeksta daje dj i d oblik', () => {
    expect(varijanteTeksta('Đorđe')).toEqual(['djordje', 'dorde']);
    expect(varijanteTeksta('Marko')).toEqual(['marko']);
  });

  it('recUPoljima preskače prazna polja', () => {
    expect(recUPoljima('dorde', [undefined, null, 'Đorđe'])).toBe(true);
    expect(recUPoljima('xyz', ['Marko', undefined])).toBe(false);
  });
});
