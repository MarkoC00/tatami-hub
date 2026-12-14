import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { EkipePrikazComponent } from './ekipe-prikaz.component';
import { AuthService } from '../../../../../../core/services/auth.service';
import { StatusTurnira, Turnir } from '../../../../../../core/models/turnir.model';

describe('EkipePrikazComponent — uzrasne kategorije za registraciju ekipe', () => {
  async function pripremi() {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]), provideHttpClient(), provideHttpClientTesting(),
        { provide: AuthService, useValue: { isKlub: () => true, klubId: () => 3, jeAdmin: () => false, jePrijavljen: () => true } },
      ],
    });
    const http = TestBed.inject(HttpTestingController);
    const fixture = TestBed.createComponent(EkipePrikazComponent);
    // Turnir bez sopstvene sezone — backend vraća kategorije aktivne sezone.
    fixture.componentRef.setInput('turnir', { id: 10, status: StatusTurnira.Aktivan, sezonaId: null } as Turnir);
    fixture.autoDetectChanges();
    await fixture.whenStable();
    return { fixture, http, el: fixture.nativeElement as HTMLElement };
  }

  const dugmad = (el: HTMLElement) => [...el.querySelectorAll<HTMLButtonElement>('.ekipe-akcije button')];

  it('učitava kategorije preko turnira (ne admin /sezone) i otključava dugmad', async () => {
    const { fixture, http, el } = await pripremi();

    expect(http.match((r) => r.url.includes('/sezone/')).length).toBe(0);
    http.match((r) => r.url.includes('/ekipe') || r.url.includes('/takmicari')).forEach((r) => r.flush({ stavke: [], ukupno: 0, stranica: 1, velicinaStranice: 20 }));
    expect(dugmad(el).every((b) => b.disabled)).toBe(true);

    http.expectOne((r) => r.url.endsWith('/turniri/10/uzrasne-kategorije')).flush([
      { id: 1, sezonaId: 1, naziv: 'Kadeti', disciplina: 'Kate', godisteMin: 2010, godisteMax: 2011, redosled: 0 },
    ]);
    await fixture.whenStable();

    expect(dugmad(el).map((b) => b.textContent!.trim())).toEqual(['Registruj kata ekipu', 'Registruj kumite ekipu']);
    expect(dugmad(el).every((b) => !b.disabled)).toBe(true);
    expect(el.textContent).not.toContain('nema definisane uzrasne kategorije');
  });
});
