import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Subject } from 'rxjs';
import { LoginComponent } from './login.component';
import { AuthService } from '../../../core/services/auth.service';

describe('LoginComponent — poruka o grešci bez dodatnog klika', () => {
  let odgovor: Subject<unknown>;

  beforeEach(() => {
    odgovor = new Subject();
    TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: { prijavi: () => odgovor } }],
    });
  });

  it('posle neuspešne prijave odmah prikazuje grešku i vraća dugme', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    const c = fixture.componentInstance;
    const el = fixture.nativeElement as HTMLElement;
    fixture.detectChanges();

    c.forma.setValue({ korisnikIme: 'klub', lozinka: 'pogresna' });
    c.prijavaSe();
    fixture.detectChanges();
    expect(el.querySelector('button[type="submit"]')!.textContent).toContain('Prijavljivanje...');

    // Server odgovori greškom "kasnije", bez ikakve akcije korisnika na stranici
    odgovor.error({ status: 401 });
    fixture.detectChanges();

    expect(el.querySelector('.auth-error')?.textContent).toContain('Pogrešno korisničko ime ili lozinka.');
    const dugme = el.querySelector<HTMLButtonElement>('button[type="submit"]')!;
    expect(dugme.textContent).toContain('Prijavi se');
    expect(dugme.disabled).toBe(false);
  });
});

describe('LoginComponent — poruka za lozinku', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [LoginComponent],
      providers: [provideRouter([]), { provide: AuthService, useValue: { prijavi: () => new Subject() } }],
    });
  });

  it('"Lozinka je obavezna." se prikazuje samo jednom', () => {
    const fixture = TestBed.createComponent(LoginComponent);
    fixture.detectChanges();
    const input = (fixture.nativeElement as HTMLElement).querySelector<HTMLInputElement>('input[type="password"]')!;
    input.dispatchEvent(new Event('blur'));
    fixture.detectChanges();
    const poruke = [...(fixture.nativeElement as HTMLElement).querySelectorAll('.field-error')]
      .filter((e) => e.textContent?.includes('Lozinka je obavezna.'));
    expect(poruke.length).toBe(1);
  });
});
