import { TestBed } from '@angular/core/testing';
import { TakmicarFormComponent } from './takmicar-form.component';
import { ITakmicar, Pojas, Pol, Takmicar } from '../../../../core/models/takmicar.model';

describe('TakmicarFormComponent — Enter = Sačuvaj', () => {
  const takmicar = {
    id: 7, klubId: 3, ime: 'Marko', prezime: 'Petrović', datumRodjenja: '2010-05-04',
    pol: Pol.muski, tezina: 45, pojas: Pojas.zuti,
  } as Takmicar;

  function napravi() {
    const fixture = TestBed.createComponent(TakmicarFormComponent);
    fixture.componentRef.setInput('klubId', 3);
    fixture.componentRef.setInput('takmicar', takmicar);
    fixture.detectChanges();
    const emitovano: ITakmicar[] = [];
    fixture.componentInstance.sacuvano.subscribe((t) => emitovano.push(t));
    return { fixture, el: fixture.nativeElement as HTMLElement, emitovano };
  }

  const enter = (cilj: Element) => {
    const e = new KeyboardEvent('keydown', { key: 'Enter', bubbles: true, cancelable: true });
    cilj.dispatchEvent(e);
    return e;
  };

  it('Enter u polju šalje iste podatke kao klik na Sačuvaj izmene', () => {
    const { el, emitovano } = napravi();
    const ime = el.querySelector<HTMLInputElement>('input[formControlName="ime"]')!;
    ime.value = 'Mirko';
    ime.dispatchEvent(new Event('input'));

    const e = enter(ime);
    expect(e.defaultPrevented).toBe(true);
    (el.querySelector('button[type="submit"]') as HTMLButtonElement).click();

    expect(emitovano.length).toBe(2);
    expect(emitovano[0]).toEqual(emitovano[1]);
    expect(emitovano[0]).toMatchObject({ id: 7, klubId: 3, ime: 'Mirko', prezime: 'Petrović' });
  });

  it('Enter u padajućoj listi takođe čuva', () => {
    const { el, emitovano } = napravi();
    enter(el.querySelector('select[formControlName="pojas"]')!);
    expect(emitovano.length).toBe(1);
  });

  it('Enter na dugmetu Otkaži ne čuva', () => {
    const { el, emitovano } = napravi();
    enter(el.querySelector('button[type="button"]')!);
    expect(emitovano.length).toBe(0);
  });

  it('neispravna forma: Enter ne šalje, prikazuje greške', () => {
    const { fixture, el, emitovano } = napravi();
    const ime = el.querySelector<HTMLInputElement>('input[formControlName="ime"]')!;
    ime.value = '';
    ime.dispatchEvent(new Event('input'));
    enter(ime);
    expect(emitovano.length).toBe(0);
    expect(fixture.componentInstance.forma.get('ime')!.touched).toBe(true);
  });

  it('fokus je u polju Ime čim se forma otvori', () => {
    const { el } = napravi();
    expect(document.activeElement).toBe(el.querySelector('input[formControlName="ime"]'));
  });
});
