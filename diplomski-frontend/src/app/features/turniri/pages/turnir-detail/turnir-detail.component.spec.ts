import { TestBed } from '@angular/core/testing';
import { ActivatedRoute, provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { Subject, of } from 'rxjs';
import { TurnirDetailComponent } from './turnir-detail.component';
import { TurnirService } from '../../../../core/services/turnir.service';
import { StatusTurnira, Turnir } from '../../../../core/models/turnir.model';
import { RezultatiZreba } from '../../../../core/models/mec-zrebanja.model';

const turnir = (izmene: Partial<Turnir>) =>
  ({
    id: 10, naziv: 'Kup', grad: 'Novi Sad', drzava: 'Srbija', mestoOdrzavanja: 'Hala',
    datumPocetkaPrijave: '2026-01-01', datumZavrsetkaPrijave: '2026-01-10', datumOdrzavanja: '2026-01-20',
    duzinaTrajanja: 1, organizator: 'Neko', email: 'a@b.rs', kontaktTelefon: '0641234567',
    kotizacijaPojedinacneRsd: 0, kotizacijaEkipneRsd: 0, kotizacijaPojedinacneEur: 0, kotizacijaEkipneEur: 0,
    brojPrijavljenih: 0, status: StatusTurnira.Zavrsen, ...izmene,
  }) as Turnir;

describe('TurnirDetailComponent — izvlačenje samo ako postoji', () => {
  let uzmiZreb: ReturnType<typeof vi.fn>;
  let odgovorZreba: Subject<RezultatiZreba | null>;

  function napravi(t: Turnir) {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]), provideHttpClient(), provideHttpClientTesting(),
        { provide: ActivatedRoute, useValue: { params: of({ id: '10' }) } },
      ],
    });
    const servis = TestBed.inject(TurnirService);
    vi.spyOn(servis, 'uzmiTurnirPoId').mockReturnValue(of(t));
    odgovorZreba = new Subject<RezultatiZreba | null>();
    uzmiZreb = vi.fn().mockReturnValue(odgovorZreba);
    servis.uzmiZreb = uzmiZreb as unknown as TurnirService['uzmiZreb'];
    const fixture = TestBed.createComponent(TurnirDetailComponent);
    fixture.detectChanges();
    return fixture;
  }

  it('bez izvlačenja: nema sekcije i nema zahteva za izvlačenje', () => {
    const fixture = napravi(turnir({ imaZreb: false }));
    expect(fixture.nativeElement.querySelector('app-zreb-prikaz')).toBeNull();
    expect(uzmiZreb).not.toHaveBeenCalled();
  });

  it('sa izvlačenjem: sekcija se prikazuje i učitava izvlačenje', () => {
    const fixture = napravi(turnir({ imaZreb: true }));
    expect(fixture.nativeElement.querySelector('app-zreb-prikaz')).not.toBeNull();
    expect(uzmiZreb).toHaveBeenCalledWith(10);
  });

  it('server vrati prazno izvlačenje: učitavanje se ugasi i ništa se ne prikazuje', () => {
    const fixture = napravi(turnir({ imaZreb: true }));
    const el = fixture.nativeElement as HTMLElement;
    expect(el.textContent).toContain('Učitavanje izvlačenja...');

    odgovorZreba.next(null);
    fixture.detectChanges();

    expect(el.textContent).not.toContain('Učitavanje izvlačenja...');
    expect(el.querySelector('.draw-section')).toBeNull();
  });
});
