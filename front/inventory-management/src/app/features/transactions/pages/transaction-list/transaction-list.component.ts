import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { TransactionService } from '../../../../core/services/transaction.service';
import { ProductService } from '../../../../core/services/product.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { Transaction, PagedResult, TransactionQueryParams, TransactionType } from '../../../../shared/models/transaction.model';
import { Product } from '../../../../shared/models/product.model';

@Component({
  selector: 'app-transaction-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './transaction-list.component.html',
  styleUrls: ['./transaction-list.component.scss']
})
export class TransactionListComponent implements OnInit, OnDestroy {
  Math = Math; // Para usar en el template
  transactions: Transaction[] = [];
  pagedResult: PagedResult<Transaction> | null = null;
  isLoading = false;
  isDeleting = false;
  
  // Filtros
  filters: TransactionQueryParams = {
    pageNumber: 1,
    pageSize: 10,
    productId: undefined,
    startDate: undefined,
    endDate: undefined,
    type: undefined,
    sortBy: 'Date',
    sortDirection: 'desc'
  };
  
  // Opciones de paginación
  pageSizeOptions = [5, 10, 25, 50];
  products: Product[] = [];
  
  // Control de búsqueda
  private searchSubject = new Subject<void>();
  private destroy$ = new Subject<void>();

  // Constantes para UI
  TransactionType = TransactionType;

  constructor(
    private transactionService: TransactionService,
    private productService: ProductService,
    private notificationService: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadTransactions();
    this.loadProducts();
    this.setupSearchDebounce();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private setupSearchDebounce(): void {
    this.searchSubject
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe(() => {
        this.filters.pageNumber = 1;
        this.loadTransactions();
      });
  }

  loadTransactions(): void {
    this.isLoading = true;
    this.transactionService.getTransactions(this.filters).subscribe({
      next: (result) => {
        this.pagedResult = result;
        this.transactions = result.items;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading transactions:', error);
        this.isLoading = false;
      }
    });
  }

  loadProducts(): void {
    this.productService.getProducts({ pageSize: 1000 }).subscribe({
      next: (result) => {
        this.products = result.items;
      },
      error: (error) => {
        console.error('Error loading products:', error);
      }
    });
  }

  // Filtros
  onProductFilterChange(value: string): void {
    this.filters.productId = value ? +value : undefined;
    this.searchSubject.next();
  }

  onStartDateChange(value: string): void {
    this.filters.startDate = value ? new Date(value) : undefined;
    this.searchSubject.next();
  }

  onEndDateChange(value: string): void {
    this.filters.endDate = value ? new Date(value) : undefined;
    this.searchSubject.next();
  }

  onTypeFilterChange(value: string): void {
    if (value === 'all') {
      this.filters.type = undefined;
    } else {
      this.filters.type = +value as TransactionType;
    }
    this.filters.pageNumber = 1;
    this.loadTransactions();
  }

  clearFilters(): void {
    this.filters = {
      pageNumber: 1,
      pageSize: this.filters.pageSize,
      productId: undefined,
      startDate: undefined,
      endDate: undefined,
      type: undefined,
      sortBy: 'Date',
      sortDirection: 'desc'
    };
    this.loadTransactions();
  }

  // Ordenamiento
  sort(column: string): void {
    if (this.filters.sortBy === column) {
      this.filters.sortDirection = this.filters.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.filters.sortBy = column;
      this.filters.sortDirection = 'asc';
    }
    this.loadTransactions();
  }

  getSortIcon(column: string): string {
    if (this.filters.sortBy !== column) {
      return 'fas fa-sort';
    }
    return this.filters.sortDirection === 'asc' ? 'fas fa-sort-up' : 'fas fa-sort-down';
  }

  // Paginación
  changePageSize(size: number): void {
    this.filters.pageSize = size;
    this.filters.pageNumber = 1;
    this.loadTransactions();
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= (this.pagedResult?.totalPages || 1)) {
      this.filters.pageNumber = page;
      this.loadTransactions();
    }
  }

  getPageNumbers(): number[] {
    if (!this.pagedResult) return [];
    
    const totalPages = this.pagedResult.totalPages;
    const currentPage = this.pagedResult.pageNumber;
    const pages: number[] = [];
    
    const startPage = Math.max(1, currentPage - 2);
    const endPage = Math.min(totalPages, currentPage + 2);
    
    for (let i = startPage; i <= endPage; i++) {
      pages.push(i);
    }
    
    return pages;
  }

  // Operaciones CRUD
  deleteTransaction(id: number, detail: string): void {
    const transactionDetail = detail || 'transacción';
    if (!confirm(`¿Está seguro de que desea eliminar esta ${transactionDetail}?`)) {
      return;
    }

    this.isDeleting = true;
    this.transactionService.deleteTransaction(id).subscribe({
      next: () => {
        this.notificationService.showSuccess(
          'Transacción Eliminada',
          'La transacción ha sido eliminada exitosamente.'
        );
        this.loadTransactions();
        this.isDeleting = false;
      },
      error: (error) => {
        console.error('Error deleting transaction:', error);
        this.isDeleting = false;
      }
    });
  }

  // Utilidades
  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }

  formatDate(date: Date): string {
    return new Intl.DateTimeFormat('es-ES', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit'
    }).format(new Date(date));
  }

  getTransactionTypeLabel(type: TransactionType): string {
    return type === TransactionType.Purchase ? 'Compra' : 'Venta';
  }

  getTransactionTypeClass(type: TransactionType): string {
    return type === TransactionType.Purchase ? 'purchase' : 'sale';
  }

  getTransactionTypeIcon(type: TransactionType): string {
    return type === TransactionType.Purchase ? 'fas fa-shopping-cart' : 'fas fa-cash-register';
  }

  getProductName(productId: number): string {
    const product = this.products.find(p => p.id === productId);
    return product ? product.name : `Producto #${productId}`;
  }

  getProductCategory(productId: number): string {
    const product = this.products.find(p => p.id === productId);
    return product ? product.category : '';
  }

  getTotalValue(): number {
    return this.transactions.reduce((total, transaction) => total + transaction.totalPrice, 0);
  }

  getPurchasesCount(): number {
    return this.transactions.filter(t => t.type === TransactionType.Purchase).length;
  }

  getSalesCount(): number {
    return this.transactions.filter(t => t.type === TransactionType.Sale).length;
  }

  getTotalQuantity(): number {
    return this.transactions.reduce((total, transaction) => total + transaction.quantity, 0);
  }
}
