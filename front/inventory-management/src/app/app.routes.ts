import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    redirectTo: '/dashboard',
    pathMatch: 'full'
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/pages/dashboard-page/dashboard-page.component')
      .then(m => m.DashboardPageComponent),
    title: 'Dashboard'
  },
  {
    path: 'products',
    loadChildren: () => import('./features/products/products.routes')
      .then(m => m.PRODUCTS_ROUTES),
    title: 'Gestión de Productos'
  },
  {
    path: 'transactions',
    loadChildren: () => import('./features/transactions/transactions.routes')
      .then(m => m.TRANSACTIONS_ROUTES),
    title: 'Gestión de Transacciones'
  },
  {
    path: '**',
    redirectTo: '/dashboard'
  }
];
