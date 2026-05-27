import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export class SrpskiValidatori {
  private static readonly VELIKO_SLOVO = /^[A-ZŠĐČĆŽ]/;
  private static readonly SAMO_SLOVA = /^[A-Za-zŠĐČĆŽšđčćž\s\-]+$/;
  private static readonly TELEFON = /^[+0][0-9\s\-\/\(\)]{5,}$/;

  static pocetnoVelikoSlovo(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      return SrpskiValidatori.VELIKO_SLOVO.test(v) ? null : { pocetnoVelikoSlovo: true };
    };
  }

  static samoSlova(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      return SrpskiValidatori.SAMO_SLOVA.test(v) ? null : { samoSlova: true };
    };
  }

  static telefon(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      return SrpskiValidatori.TELEFON.test(v) ? null : { telefon: true };
    };
  }

  static opsegGodina(min: number, max: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      const datum = new Date(v);
      const danas = new Date();
      const mesecRanije = danas.getMonth() < datum.getMonth() ||
        (danas.getMonth() === datum.getMonth() && danas.getDate() < datum.getDate());
      const godine = danas.getFullYear() - datum.getFullYear() - (mesecRanije ? 1 : 0);
      if (godine < min) return { premlad: { min } };
      if (godine > max) return { prestaro: { max } };
      return null;
    };
  }

  static datumUBuducnosti(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      return new Date(v) > new Date() ? null : { datumUBuducnosti: true };
    };
  }

  static krajPrijavePreTurnira(kontrolaDatumaTurnira: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.parent) return null;
      const krajPrijave = control.value;
      const datumTurnira = control.parent.get(kontrolaDatumaTurnira)?.value;
      if (!krajPrijave || !datumTurnira) return null;
      return new Date(krajPrijave) < new Date(datumTurnira) ? null : { krajPrijavePreTurnira: true };
    };
  }

  static pocetakPreKraja(kontrolaKraja: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.parent) return null;
      const pocetak = control.value;
      const kraj = control.parent.get(kontrolaKraja)?.value;
      if (!pocetak || !kraj) return null;
      return new Date(pocetak) < new Date(kraj) ? null : { pocetakPreKraja: true };
    };
  }

  static maxDveDecimale(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (v === null || v === '' || v === undefined) return null;
      const deo = v.toString().split('.')[1];
      return !deo || deo.length <= 2 ? null : { maxDveDecimale: true };
    };
  }

  static pocetakPreTurnira(kontrolaDatumaTurnira: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.parent) return null;
      const pocetak = control.value;
      const datumTurnira = control.parent.get(kontrolaDatumaTurnira)?.value;
      if (!pocetak || !datumTurnira) return null;
      return new Date(pocetak) < new Date(datumTurnira) ? null : { pocetakPreTurnira: true };
    };
  }
}
