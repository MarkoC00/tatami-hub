import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { Subject } from 'rxjs';
import { AdminComponent } from './admin.component';
import { TurnirService } from '../../core/services/turnir.service';
import { Turnir } from '../../core/models/turnir.model';

describe('AdminComponent — prikaz se osvežava čim stigne odgovor servera', () => {
  let zahtevi: Subject<Turnir[]>;

  beforeEach(() => {
    zahtevi = new Subject();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    vi.spyOn(TestBed.inject(TurnirService), 'getZahtevi').mockReturnValue(zahtevi);
  });

  it('greška pri učitavanju zahteva se prikaže bez dodatnog klika', () => {
    const fixture = TestBed.createComponent(AdminComponent);
    fixture.detectChanges();
    const el = fixture.nativeElement as HTMLElement;
    expect(el.textContent).toContain('Učitavanje zahteva...');

    zahtevi.error({ status: 500 });
    fixture.detectChanges();

    expect(el.textContent).toContain('Greška pri učitavanju zahteva.');
    expect(el.textContent).not.toContain('Učitavanje zahteva...');
  });

  it('stigli zahtevi se prikažu bez dodatnog klika', () => {
    const fixture = TestBed.createComponent(AdminComponent);
    fixture.detectChanges();

    zahtevi.next([{ id: 1, naziv: 'Kup Vojvodine', status: 'NaCekanju', datumOdrzavanja: '2027-03-01' } as Turnir]);
    fixture.detectChanges();

    expect((fixture.nativeElement as HTMLElement).textContent).toContain('Kup Vojvodine');
  });
});
