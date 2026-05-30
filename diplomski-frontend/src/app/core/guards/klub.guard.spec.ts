import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { vi } from 'vitest';
import { AuthService } from '../services/auth.service';
import { klubGuard } from './klub.guard';

describe('klubGuard', () => {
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
    return TestBed.runInInjectionContext(() => klubGuard({} as never, {} as never));
  }

  it('propušta klub korisnika', () => {
    mockAuth.isKlub.mockReturnValue(true);
    mockAuth.jeAdmin.mockReturnValue(false);
    mockAuth.jePrijavljen.mockReturnValue(true);
    expect(pokreni()).toBe(true);
  });

  it('propušta admina', () => {
    mockAuth.isKlub.mockReturnValue(false);
    mockAuth.jeAdmin.mockReturnValue(true);
    mockAuth.jePrijavljen.mockReturnValue(true);
    expect(pokreni()).toBe(true);
  });

  it('preusmerava prijavljenog ali ne-klub na /', () => {
    mockAuth.isKlub.mockReturnValue(false);
    mockAuth.jeAdmin.mockReturnValue(false);
    mockAuth.jePrijavljen.mockReturnValue(true);
    expect(pokreni()).toBe(false);
    expect(mockRouter.navigate).toHaveBeenCalledWith(['/']);
  });

  it('preusmerava neprijavljenog na /login', () => {
    mockAuth.isKlub.mockReturnValue(false);
    mockAuth.jeAdmin.mockReturnValue(false);
    mockAuth.jePrijavljen.mockReturnValue(false);
    expect(pokreni()).toBe(false);
    expect(mockRouter.navigate).toHaveBeenCalledWith(['/login']);
  });
});
