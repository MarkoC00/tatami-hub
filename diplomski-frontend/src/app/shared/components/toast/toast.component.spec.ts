import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { ToastComponent } from './toast.component';
import { ToastService } from '../../../core/services/toast.service';

describe('ToastComponent', () => {
  let servis: ToastService;
  let router: Router;

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [ToastComponent] }).compileComponents();
    servis = TestBed.inject(ToastService);
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  function prikazi() {
    const f = TestBed.createComponent(ToastComponent);
    f.detectChanges();
    return f;
  }

  it('klik na toast sa linkom vodi na stranicu i zatvara toast', () => {
    servis.show('Imate 2 zahteva', 'info', { link: { putanja: '/admin', queryParams: { tab: 'zahtevi' } } });
    const f = prikazi();
    const el = f.nativeElement.querySelector('.toast') as HTMLElement;
    expect(el.textContent).toContain('Pregledaj');
    el.click();
    expect(router.navigate).toHaveBeenCalledWith(['/admin'], { queryParams: { tab: 'zahtevi' } });
    expect(servis.toasts().length).toBe(0);
  });

  it('klik na običan toast ga samo zatvara', () => {
    servis.show('Sačuvano', 'success');
    const f = prikazi();
    (f.nativeElement.querySelector('.toast') as HTMLElement).click();
    expect(router.navigate).not.toHaveBeenCalled();
    expect(servis.toasts().length).toBe(0);
  });

  it('trajanje se i dalje može zadati brojem', () => {
    vi.useFakeTimers();
    servis.show('Kratko', 'info', 1000);
    expect(servis.toasts().length).toBe(1);
    vi.advanceTimersByTime(1000);
    expect(servis.toasts().length).toBe(0);
    vi.useRealTimers();
  });
});
