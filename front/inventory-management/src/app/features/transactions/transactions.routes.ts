import { Routes } from '@angular/router';

export const TRANSACTIONS_ROUTES: Routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full'
  },
  {
    path: 'list',
    loadComponent: () => import('./pages/transaction-list/transaction-list.component')
      .then(m => m.TransactionListComponent),
    title: 'Lista de Transacciones'
  },
  {
    path: 'create',
    loadComponent: () => import('./pages/transaction-form/transaction-form.component')
      .then(m => m.TransactionFormComponent),
    title: 'Crear Transacción'
  },
  {
    path: 'edit/:id',
    loadComponent: () => import('./pages/transaction-form/transaction-form.component')
      .then(m => m.TransactionFormComponent),
    title: 'Editar Transacción'
  },
  {
    path: 'view/:id',
    loadComponent: () => import('./pages/transaction-detail/transaction-detail.component')
      .then(m => m.TransactionDetailComponent),
    title: 'Detalle de la Transacción'
  },
  {
    path: 'sale',
    loadComponent: () => import('./pages/sale-form/sale-form.component')
      .then(m => m.SaleFormComponent),
    title: 'Procesar Venta'
  },
  {
    path: 'purchase',
    loadComponent: () => import('./pages/purchase-form/purchase-form.component')
      .then(m => m.PurchaseFormComponent),
    title: 'Procesar Compra'
  }
];
