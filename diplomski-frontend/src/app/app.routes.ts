import { Routes } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { HomeComponent } from './features/home/home.component';
import { TurniriListComponent } from './features/turniri/pages/turniri-list/turniri-list.component';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';
import { klubGuard } from './core/guards/klub.guard';

export const routes: Routes = [
  // Auth pages — outside main layout (full-page design)
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'registracija',
    loadComponent: () => import('./features/auth/register/register.component').then(m => m.RegisterComponent)
  },

  // Main layout
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', component: HomeComponent },
      { path: 'turniri', component: TurniriListComponent },
      {
        path: 'turniri/:id',
        loadComponent: () => import('./features/turniri/pages/turnir-detail/turnir-detail.component').then(m => m.TurnirDetailComponent)
      },
      {
        path: 'klubovi',
        loadComponent: () => import('./features/klubovi/pages/klubovi-list/klubovi-list.component').then(m => m.KlubowiListComponent)
      },
      {
        path: 'klubovi/:id',
        loadComponent: () => import('./features/klubovi/pages/klub-detail/klub-detail.component').then(m => m.KlubDetailComponent)
      },
      {
        path: 'moj-klub',
        canActivate: [klubGuard],
        loadComponent: () => import('./features/moj-klub/moj-klub.component').then(m => m.MojKlubComponent)
      },
      {
        path: 'admin',
        canActivate: [adminGuard],
        loadComponent: () => import('./features/admin/admin.component').then(m => m.AdminComponent)
      },
      {
        path: '**',
        loadComponent: () => import('./features/not-found/not-found.component').then(m => m.NotFoundComponent)
      }
    ]
  }
];
