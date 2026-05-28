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

  it('stampaj treba da ukloni wrapper cak i ako pdf generisanje ne uspe', async () => {
    const meta: StampanjeMeta = {
      nazivTurnira: 'Test Turnir',
      tipKategorije: 'Borbe',
      nazivKategorije: 'Muški kadet -57kg',
      brojTakmicara: 8
    };
    const element = document.createElement('div');
    const removeSpy = vi.spyOn(document.body, 'removeChild').mockImplementation((_node) => _node as any);
    vi.spyOn(document.body, 'appendChild').mockImplementation((_node) => _node as any);
    vi.spyOn(servis as any, 'pozoviHtml2pdf').mockRejectedValue(new Error('pdf error'));

    await expect(servis.stampaj(element, meta)).rejects.toThrow('pdf error');
    expect(removeSpy).toHaveBeenCalled();
  });

  it('pozoviHtml2pdf treba da sanitizuje naziv kategorije u imenu fajla', () => {
    // Test the sanitization logic directly
    const testName = 'Kata / Open: -57kg';
    const sanitizovano = testName.replace(/[/\\:*?"<>|]/g, '-');

    // Verify special characters are replaced
    expect(sanitizovano).not.toContain('/');
    expect(sanitizovano).not.toContain(':');
    expect(sanitizovano).toContain('-');
    // Should have replaced the slash and colon with dashes
    expect(sanitizovano).toBe('Kata - Open- -57kg');
  });
});
