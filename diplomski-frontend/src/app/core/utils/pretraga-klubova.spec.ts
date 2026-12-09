import { IKlub } from '../models/klub.model';
import { filtrirajKlubove, normalizujTelefon } from './pretraga-klubova';

describe('pretraga-klubova', () => {
  const klub = (id: number, izmene: Partial<IKlub>): IKlub => ({
    id,
    naziv: 'Klub',
    grad: 'Grad',
    drzava: 'Srbija',
    adresa: 'Ulica 1',
    postanskiBroj: 11000,
    email: 'klub@example.com',
    brojTelefona: '011 000-0000',
    trener: 'Neko Nekić',
    ...izmene,
  });

  const klubovi = [
    klub(1, { naziv: 'Karate Klub Vojin', grad: 'Novi Sad', trener: 'Marko Marković', email: 'vojin@karate.rs', brojTelefona: '+381 64 123-4567' }),
    klub(2, { naziv: 'KK Čačak', grad: 'Čačak', trener: 'Đorđe Đorđević', brojTelefona: '032 555 111' }),
    klub(3, { naziv: 'Judo Klub Beograda', grad: 'Beograd', trener: 'Marko Petrović', drzava: 'Srbija' }),
    klub(4, { naziv: 'Karate Klub Zagreb', grad: 'Zagreb', drzava: 'Hrvatska', trener: undefined, email: undefined, brojTelefona: '+385 91 234 5678' }),
  ];
  const ids = (termin: string) => filtrirajKlubove(klubovi, termin).map((k) => k.id);

  it('prazan unos vraća sve', () => {
    expect(ids('')).toEqual([1, 2, 3, 4]);
    expect(ids('   ')).toEqual([1, 2, 3, 4]);
  });

  it('traži po nazivu, gradu, državi, emailu i treneru', () => {
    expect(ids('vojin')).toEqual([1]);
    expect(ids('novi sad')).toEqual([1]);
    expect(ids('hrvatska')).toEqual([4]);
    expect(ids('vojin@karate')).toEqual([1]);
    expect(ids('petrović')).toEqual([3]);
  });

  it('ne razlikuje velika/mala slova ni kvačice', () => {
    expect(ids('CACAK')).toEqual([2]);
    expect(ids('dorde')).toEqual([2]);
    expect(ids('djordjevic')).toEqual([2]);
    expect(ids('petrovic')).toEqual([3]);
  });

  it('više reči: svaka mora da se nađe u nekom polju', () => {
    expect(ids('marko')).toEqual([1, 3]);
    expect(ids('beograd marko')).toEqual([3]);
    expect(ids('beograd zagreb')).toEqual([]);
  });

  it('telefon: po ciframa, +381 i 0 su isto', () => {
    expect(ids('0641234')).toEqual([1]);
    expect(ids('064 123 4567')).toEqual([1]);
    expect(ids('+381 64 123')).toEqual([1]);
    expect(ids('032/555')).toEqual([2]);
    expect(ids('+385 91')).toEqual([4]);
  });

  it('nema rezultata', () => expect(ids('xyz')).toEqual([]));

  it('normalizujTelefon', () => {
    expect(normalizujTelefon('+381 (64) 123-45')).toBe('06412345');
    expect(normalizujTelefon('00381641')).toBe('0641');
  });
});
