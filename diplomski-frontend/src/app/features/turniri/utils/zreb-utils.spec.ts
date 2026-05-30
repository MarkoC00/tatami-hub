import { MecZrebanja } from '../../../core/models/mec-zrebanja.model';
import {
  imaDveNoge,
  meceviNoge,
  rundeZaNoge,
  meceviRunde,
  paroviMeceva,
  nadjiFinale,
  nadjiTreceMestoGrand,
  nadjiTreceMestoJednaNoga
} from './zreb-utils';

function napraviMec(override: Partial<MecZrebanja> = {}): MecZrebanja {
  return {
    id: 1,
    runda: 1,
    brojMecaURundi: 1,
    noga: 1,
    jeFinale: false,
    jeTreceMesto: false,
    takmicar1: null,
    takmicar2: null,
    takmicar1JeBye: false,
    takmicar2JeBye: false,
    pobednik: null,
    ...override,
  } as unknown as MecZrebanja;
}

describe('ZrebUtils', () => {

  describe('imaDveNoge', () => {
    it('vraća false za praznu listu', () => expect(imaDveNoge([])).toBe(false));
    it('vraća false za jednu nogu', () => {
      expect(imaDveNoge([napraviMec({ noga: 1 })])).toBe(false);
    });
    it('vraća true kada postoji noga 2', () => {
      expect(imaDveNoge([napraviMec({ noga: 1 }), napraviMec({ noga: 2 })])).toBe(true);
    });
  });

  describe('meceviNoge', () => {
    const mecevi = [
      napraviMec({ id: 1, noga: 1, runda: 1 }),
      napraviMec({ id: 2, noga: 2, runda: 1 }),
      napraviMec({ id: 3, noga: 1, runda: 2 }),
      napraviMec({ id: 4, noga: 1, jeFinale: true }),
      napraviMec({ id: 5, noga: 1, jeTreceMesto: true }),
    ];

    it('filtrira po nozi i isključuje finale i treće mesto', () => {
      const r = meceviNoge(mecevi, 1);
      expect(r.map(m => m.id)).toEqual([1, 3]);
    });

    it('vraća praznu listu za noge bez mečeva', () => {
      expect(meceviNoge(mecevi, 3)).toEqual([]);
    });
  });

  describe('rundeZaNoge', () => {
    const mecevi = [
      napraviMec({ noga: 1, runda: 1 }),
      napraviMec({ noga: 1, runda: 2 }),
      napraviMec({ noga: 1, runda: 3 }),
    ];

    it('vraća niz rundi [1, 2, 3]', () => {
      expect(rundeZaNoge(mecevi, 1)).toEqual([1, 2, 3]);
    });

    it('vraća prazno za nepostojeću nogu', () => {
      expect(rundeZaNoge(mecevi, 2)).toEqual([]);
    });
  });

  describe('meceviRunde', () => {
    const mecevi = [
      napraviMec({ id: 1, noga: 1, runda: 1, brojMecaURundi: 1 }),
      napraviMec({ id: 2, noga: 1, runda: 1, brojMecaURundi: 2 }),
      napraviMec({ id: 3, noga: 1, runda: 2, brojMecaURundi: 1 }),
    ];

    it('vraća meče za tačnu nogu i rundu', () => {
      const r = meceviRunde(mecevi, 1, 1);
      expect(r.map(m => m.id)).toEqual([1, 2]);
    });

    it('sortira po brojMecaURundi', () => {
      const pomešani = [mecevi[1], mecevi[0]];
      const r = meceviRunde(pomešani, 1, 1);
      expect(r[0].id).toBe(1);
    });
  });

  describe('paroviMeceva', () => {
    const mecevi = [
      napraviMec({ id: 1, noga: 1, runda: 1, brojMecaURundi: 1 }),
      napraviMec({ id: 2, noga: 1, runda: 1, brojMecaURundi: 2 }),
      napraviMec({ id: 3, noga: 1, runda: 1, brojMecaURundi: 3 }),
    ];

    it('grupiše po dva meca u par', () => {
      const parovi = paroviMeceva(mecevi, 1, 1);
      expect(parovi.length).toBe(2);
      expect(parovi[0][0].id).toBe(1);
      expect(parovi[0][1]!.id).toBe(2);
      expect(parovi[1][0].id).toBe(3);
      expect(parovi[1][1]).toBeNull();
    });
  });

  describe('nadjiFinale', () => {
    it('vraća null za praznu listu', () => expect(nadjiFinale([])).toBeNull());
    it('pronalazi finale', () => {
      const finale = napraviMec({ id: 99, jeFinale: true });
      expect(nadjiFinale([napraviMec(), finale])!.id).toBe(99);
    });
  });

  describe('nadjiTreceMestoGrand', () => {
    it('vraća treće mesto grand (noga null)', () => {
      const trece = napraviMec({ id: 88, jeTreceMesto: true, noga: null as unknown as number });
      expect(nadjiTreceMestoGrand([napraviMec(), trece])!.id).toBe(88);
    });
    it('ne vraća treće mesto sa nogom', () => {
      const trece = napraviMec({ id: 88, jeTreceMesto: true, noga: 1 });
      expect(nadjiTreceMestoGrand([trece])).toBeNull();
    });
  });

  describe('nadjiTreceMestoJednaNoga', () => {
    it('vraća treće mesto sa nogom != null', () => {
      const trece = napraviMec({ id: 77, jeTreceMesto: true, noga: 1 });
      expect(nadjiTreceMestoJednaNoga([napraviMec(), trece])!.id).toBe(77);
    });
    it('ne vraća treće mesto grand', () => {
      const trece = napraviMec({ id: 77, jeTreceMesto: true, noga: null as unknown as number });
      expect(nadjiTreceMestoJednaNoga([trece])).toBeNull();
    });
  });
});
