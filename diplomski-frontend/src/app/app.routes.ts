import { Routes } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { HomeComponent } from './features/home/home.component';
import { TurniriListComponent } from './features/turniri/pages/turniri-list/turniri-list.component';

export const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      {
        path: '',
        component: HomeComponent
      },
      {
        path: 'turniri',
        component: TurniriListComponent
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
        path: 'takmicari',
        loadComponent: () => import('./features/takmicari/pages/takmicari-list/takmicari-list.component').then(m => m.TakmicariListComponent)
      },
      {
        path: 'takmicari/:id',
        loadComponent: () => import('./features/takmicari/pages/takmicar-detail/takmicar-detail.component').then(m => m.TakmicarDetailComponent)
      },
      {
        path: 'prijave',
        loadComponent: () => import('./features/prijave/pages/prijave-list/prijave-list.component').then(m => m.PrijaveListComponent)
      },
      {
        path: 'turniri/:id',
        loadComponent: () => import('./features/turniri/pages/turnir-detail/turnir-detail.component').then(m => m.TurnirDetailComponent)
      },
      {
        path: '**',
        redirectTo: ''
      }
    ]
  }
];
