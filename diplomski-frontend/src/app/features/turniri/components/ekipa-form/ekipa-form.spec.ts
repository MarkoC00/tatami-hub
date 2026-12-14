import { ChangeDetectorRef } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { EkipaFormComponent } from './ekipa-form.component';

describe('EkipaFormComponent — prikaz koraka', () => {
  function napravi(tip: 'kata' | 'kumite') {
    const fixture = TestBed.createComponent(EkipaFormComponent);
    fixture.componentRef.setInput('tip', tip);
    fixture.componentRef.setInput('uzrasneKategorije', [
      { id: 1, sezonaId: 1, naziv: 'Kadeti', disciplina: 'Kate', godisteMin: 2010, godisteMax: 2011, redosled: 0 },
    ]);
    fixture.detectChanges();
    return fixture;
  }

  const oznaka = (el: HTMLElement) => el.querySelector('.korak-oznaka')!.textContent!.trim();

  it('kata ekipa ima 3 koraka i poslednji je "Korak 3/3"', () => {
    const fixture = napravi('kata');
    const el = fixture.nativeElement as HTMLElement;
    expect(oznaka(el)).toBe('Korak 1/3');
    expect(el.querySelectorAll('.koraci li').length).toBe(3);

    fixture.componentInstance.korak = 4;
    fixture.componentRef.injector.get(ChangeDetectorRef).markForCheck();
    fixture.detectChanges();
    expect(oznaka(el)).toBe('Korak 3/3');
  });

  it('kumite ekipa ima 4 koraka', () => {
    const el = napravi('kumite').nativeElement as HTMLElement;
    expect(oznaka(el)).toBe('Korak 1/4');
    expect(el.querySelectorAll('.koraci li').length).toBe(4);
  });

  it('dugmad koriste stil sajta', () => {
    const el = napravi('kata').nativeElement as HTMLElement;
    const dugmad = [...el.querySelectorAll<HTMLButtonElement>('.akcije button')];
    expect(dugmad.map((b) => b.textContent!.trim())).toEqual(['Otkaži', 'Dalje']);
    expect(dugmad[0].classList).toContain('btn-secondary');
    expect(dugmad[1].classList).toContain('btn-primary');
  });
});
