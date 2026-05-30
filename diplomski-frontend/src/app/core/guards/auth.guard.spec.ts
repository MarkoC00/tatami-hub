import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { AuthService } from '../services/auth.service';
import { authGuard } from './auth.guard';

describe('authGuard', () => {
  const mockAuth = { jePrijavljen: vi.fn(), jeAdmin: vi.fn(), isKlub: vi.fn(), klubId: vi.fn(), korisnikIme: vi.fn() };
  const mockRouter = { navigate: vi.fn() };

  beforeEach(() => {
    vi.clearAllMocks();
    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: mockAuth },
        { provide: Router, useValue: mockRouter },
      ],
    });
  });

  function pokreni() {
    return TestBed.runInInjectionContext(() => authGuard({} as never, {} as never));
  }

  it('propušta prijavljenog korisnika', () => {
    mockAuth.jePrijavljen.mockReturnValue(true);
    expect(pokreni()).toBe(true);
    expect(mockRouter.navigate).not.toHaveBeenCalled();
  });

  it('preusmerava na /login za neprijavljenog', () => {
    mockAuth.jePrijavljen.mockReturnValue(false);
    expect(pokreni()).toBe(false);
    expect(mockRouter.navigate).toHaveBeenCalledWith(['/login']);
  });
});
