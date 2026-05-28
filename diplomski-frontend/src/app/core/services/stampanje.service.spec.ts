import { TestBed } from '@angular/core/testing';
import { vi } from 'vitest';
import { StampanjeService, StampanjeMeta } from './stampanje.service';

describe('StampanjeService', () => {
  let servis: StampanjeService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    servis = TestBed.inject(StampanjeService);
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('treba da se kreira', () => {
    expect(servis).toBeTruthy();
  });

  it('stampaj treba da doda i ukloni wrapper element iz DOM-a', async () => {
    const meta: StampanjeMeta = {
      nazivTurnira: 'Test Turnir',
      tipKategorije: 'Borbe',
      nazivKategorije: 'Muški kadet -57kg',
      brojTakmicara: 8
    };
    const element = document.createElement('div');
    element.innerHTML = '<p>Bracket sadržaj</p>';

    const appendSpy = vi.spyOn(document.body, 'appendChild');
    const removeSpy = vi.spyOn(document.body, 'removeChild');
    vi.spyOn(servis as any, 'pozoviHtml2pdf').mockResolvedValue(undefined);

    await servis.stampaj(element, meta);

    expect(appendSpy).toHaveBeenCalled();
    expect(removeSpy).toHaveBeenCalled();
  });
});
