import { TipPrijave } from './turnir.model';

export interface ITurnirTakmicar {
  id: number;
  turnirId: number;
  takmicarId: number;
  tipPrijave: TipPrijave;
  takmicar?: any;
  turnir?: any;
}

export class TurnirTakmicar implements ITurnirTakmicar {
  id: number = 0;
  turnirId: number = 0;
  takmicarId: number = 0;
  tipPrijave: TipPrijave = TipPrijave.PojedinacneKate;
  takmicar?: any;
  turnir?: any;

  constructor(data?: Partial<TurnirTakmicar>) {
    Object.assign(this, data);
  }
}
