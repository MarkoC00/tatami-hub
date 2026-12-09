import { TestBed } from '@angular/core/testing';
import { TurnirFormComponent } from './turnir-form.component';
import { IKlub } from '../../../../core/models/klub.model';
import { Turnir } from '../../../../core/models/turnir.model';

describe('TurnirFormComponent — popunjavanje iz kluba', () => {
  const klub: IKlub = {
    id: 1, naziv: 'KK Vojin', grad: 'Novi Sad', drzava: 'Srbija', adresa: 'Ulica 1',
    postanskiBroj: 21000, email: 'vojin@karate.rs', brojTelefona: '0641234567', trener: 'Marko Marković',
  };

  function napravi(k: IKlub | null, turnir?: Turnir) {
    const fixture = TestBed.createComponent(TurnirFormComponent);
    fixture.componentRef.setInput('klub', k);
    if (turnir) fixture.componentRef.setInput('turnir', turnir);
    fixture.detectChanges();
    return fixture.componentInstance.forma;
  }

  it('novi zahtev: popunjava organizatora, email, telefon i klub organizatora', () => {
    const f = napravi(klub);
    expect(f.value.organizator).toBe('Marko Marković');
    expect(f.value.email).toBe('vojin@karate.rs');
    expect(f.value.kontaktTelefon).toBe('0641234567');
    expect(f.value.organizatorKlub).toBe('KK Vojin');
  });

  it('klub bez trenera: organizator ostaje prazan', () => {
    const f = napravi({ ...klub, trener: undefined });
    expect(f.value.organizator).toBe('');
    expect(f.value.organizatorKlub).toBe('KK Vojin');
  });

  it('klub stigne kasnije: popunjava se tada', () => {
    const fixture = TestBed.createComponent(TurnirFormComponent);
    fixture.detectChanges();
    expect(fixture.componentInstance.forma.value.email).toBe('');
    fixture.componentRef.setInput('klub', klub);
    fixture.detectChanges();
    expect(fixture.componentInstance.forma.value.email).toBe('vojin@karate.rs');
  });

  it('izmena postojećeg turnira: ne dira sačuvane podatke', () => {
    const turnir = { organizator: 'Neko Drugi', email: 'drugi@x.rs', kontaktTelefon: '0601111111', organizatorKlub: '' } as Turnir;
    const f = napravi(klub, turnir);
    expect(f.value.organizator).toBe('Neko Drugi');
    expect(f.value.email).toBe('drugi@x.rs');
    expect(f.value.organizatorKlub).toBe('');
  });
});
