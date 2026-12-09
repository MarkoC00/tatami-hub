import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export class SrpskiValidatori {
  private static readonly VELIKO_SLOVO = /^[A-ZŠĐČĆŽ]/;
  private static readonly SAMO_SLOVA = /^[A-Za-zŠĐČĆŽšđčćž\s\-]+$/;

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

  /**
   * Datum rođenja sa starosnim opsegom [min, max] godina.
   * Greške: `datumNevalidan` (nije datum, godina sa više od 4 cifre, datum u budućnosti),
   * `premlad: { min }`, `prestaro: { max }`.
   */
  static opsegGodina(min: number, max: number): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      const datum = SrpskiValidatori.parsirajDatum(v);
      if (!datum) return { datumNevalidan: true };
      const danas = new Date();
      danas.setHours(0, 0, 0, 0);
      if (datum > danas) return { datumNevalidan: true };
      const mesecRanije = danas.getMonth() < datum.getMonth() ||
        (danas.getMonth() === datum.getMonth() && danas.getDate() < datum.getDate());
      const godine = danas.getFullYear() - datum.getFullYear() - (mesecRanije ? 1 : 0);
      if (godine < min) return { premlad: { min } };
      if (godine > max) return { prestaro: { max } };
      return null;
    };
  }

  /** "yyyy-mm-dd" (tačno 4 cifre za godinu) ili Date → lokalni datum u ponoć; inače null. */
  private static parsirajDatum(v: unknown): Date | null {
    if (v instanceof Date) {
      if (isNaN(v.getTime())) return null;
      return new Date(v.getFullYear(), v.getMonth(), v.getDate());
    }
    const m = /^(\d{4})-(\d{2})-(\d{2})/.exec(String(v));
    if (!m) return null;
    const [g, mes, dan] = [+m[1], +m[2], +m[3]];
    const datum = new Date(g, mes - 1, dan);
    const ispravan =
      datum.getFullYear() === g && datum.getMonth() === mes - 1 && datum.getDate() === dan;
    return ispravan ? datum : null;
  }

  static datumUBuducnosti(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      const v = control.value;
      if (!v) return null;
      const datum = this.parseDateTimeLocal(v);
      if (datum === null) return null;
      return new Date(datum) > new Date() ? null : { datumUBuducnosti: true };
    };
  }

  static krajPrijavePreTurnira(kontrolaDatumaTurnira: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.parent) return null;
      const krajPrijaveRaw = control.value;
      const datumTurniraRaw = control.parent.get(kontrolaDatumaTurnira)?.value;
      if (!krajPrijaveRaw || !datumTurniraRaw) return null;
      const krajPrijave = this.parseDateTimeLocal(krajPrijaveRaw);
      const datumTurnira = this.parseDateTimeLocal(datumTurniraRaw);
      if (krajPrijave === null || datumTurnira === null) return null;
      return krajPrijave < datumTurnira ? null : { krajPrijavePreTurnira: true };
    };
  }

  static pocetakPreKraja(kontrolaKraja: string): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {
      if (!control.parent) return null;
      const pocetakRaw = control.value;
      const krajRaw = control.parent.get(kontrolaKraja)?.value;
      if (!pocetakRaw || !krajRaw) return null;
      const pocetak = this.parseDateTimeLocal(pocetakRaw);
      const kraj = this.parseDateTimeLocal(krajRaw);
      if (pocetak === null || kraj === null) return null;
      return pocetak < kraj ? null : { pocetakPreKraja: true };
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
      const pocetakRaw = control.value;
      const datumTurniraRaw = control.parent.get(kontrolaDatumaTurnira)?.value;
      if (!pocetakRaw || !datumTurniraRaw) return null;
      const pocetak = this.parseDateTimeLocal(pocetakRaw);
      const datumTurnira = this.parseDateTimeLocal(datumTurniraRaw);
      if (pocetak === null || datumTurnira === null) return null;
      return pocetak < datumTurnira ? null : { pocetakPreTurnira: true };
    };
  }

  private static parseDateTimeLocal(value: string): number | null {
    if (!value) return null;
    const normalized = value.length === 16 ? value + ':00' : value;
    const date = new Date(normalized);
    if (isNaN(date.getTime())) return null;
    return date.getTime();
  }
}
