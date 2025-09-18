import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Subject, debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { ProductService } from '../../../../core/services/product.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { Product, PagedResult, QueryParams } from '../../../../shared/models/product.model';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [CommonModule, RouterModule, FormsModule],
  templateUrl: './product-list.component.html',
  styleUrls: ['./product-list.component.scss']
})
export class ProductListComponent implements OnInit, OnDestroy {
  Math = Math; // Para usar en el template
  products: Product[] = [];
  pagedResult: PagedResult<Product> | null = null;
  isLoading = false;
  isDeleting = false;
  
  // Filtros
  filters: QueryParams = {
    pageNumber: 1,
    pageSize: 10,
    nameFilter: '',
    categoryFilter: '',
    isActiveFilter: undefined,
    sortBy: 'Name',
    sortDirection: 'asc'
  };
  
  // Opciones de paginación
  pageSizeOptions = [5, 10, 25, 50];
  categories: string[] = [];
  
  // Control de búsqueda
  private searchSubject = new Subject<string>();
  private destroy$ = new Subject<void>();

  constructor(
    private productService: ProductService,
    private notificationService: NotificationService
  ) {}

  ngOnInit(): void {
    this.loadProducts();
    this.loadCategories();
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
        this.loadProducts();
      });
  }

  loadProducts(): void {
    this.isLoading = true;
    this.productService.getProducts(this.filters).subscribe({
      next: (result) => {
        this.pagedResult = result;
        this.products = result.items;
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.isLoading = false;
      }
    });
  }

  loadCategories(): void {
    this.productService.getCategories().subscribe({
      next: (categories) => {
        this.categories = categories;
      },
      error: (error) => {
        console.error('Error loading categories:', error);
      }
    });
  }

  // Filtros
  onNameFilterChange(value: string): void {
    this.filters.nameFilter = value;
    this.searchSubject.next(value);
  }

  onCategoryFilterChange(value: string): void {
    this.filters.categoryFilter = value;
    this.filters.pageNumber = 1;
    this.loadProducts();
  }

  onStatusFilterChange(value: string): void {
    if (value === 'all') {
      this.filters.isActiveFilter = undefined;
    } else {
      this.filters.isActiveFilter = value === 'active';
    }
    this.filters.pageNumber = 1;
    this.loadProducts();
  }

  clearFilters(): void {
    this.filters = {
      pageNumber: 1,
      pageSize: this.filters.pageSize,
      nameFilter: '',
      categoryFilter: '',
      isActiveFilter: undefined,
      sortBy: 'Name',
      sortDirection: 'asc'
    };
    this.loadProducts();
  }

  // Ordenamiento
  sort(column: string): void {
    if (this.filters.sortBy === column) {
      this.filters.sortDirection = this.filters.sortDirection === 'asc' ? 'desc' : 'asc';
    } else {
      this.filters.sortBy = column;
      this.filters.sortDirection = 'asc';
    }
    this.loadProducts();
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
    this.loadProducts();
  }

  goToPage(page: number): void {
    if (page >= 1 && page <= (this.pagedResult?.totalPages || 1)) {
      this.filters.pageNumber = page;
      this.loadProducts();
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
  deleteProduct(id: number, name: string): void {
    if (!confirm(`¿Está seguro de que desea eliminar el producto "${name}"?`)) {
      return;
    }

    this.isDeleting = true;
    this.productService.deleteProduct(id).subscribe({
      next: () => {
        this.notificationService.showSuccess(
          'Producto Eliminado',
          `El producto "${name}" ha sido eliminado exitosamente.`
        );
        this.loadProducts();
        this.isDeleting = false;
      },
      error: (error) => {
        console.error('Error deleting product:', error);
        this.isDeleting = false;
      }
    });
  }

  toggleProductStatus(product: Product): void {
    const newStatus = !product.isActive;
    const statusText = newStatus ? 'activar' : 'desactivar';
    
    if (!confirm(`¿Está seguro de que desea ${statusText} el producto "${product.name}"?`)) {
      return;
    }

    const updateRequest = {
      id: product.id,
      name: product.name,
      description: product.description,
      category: product.category,
      imageUrl: product.imageUrl,
      price: product.price,
      stock: product.stock,
      isActive: newStatus
    };

    this.productService.updateProduct(product.id, updateRequest).subscribe({
      next: () => {
        this.notificationService.showSuccess(
          'Estado Actualizado',
          `El producto "${product.name}" ha sido ${newStatus ? 'activado' : 'desactivado'} exitosamente.`
        );
        this.loadProducts();
      },
      error: (error) => {
        console.error('Error updating product status:', error);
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

  getStockClass(stock: number): string {
    if (stock === 0) return 'stock-zero';
    if (stock < 10) return 'stock-low';
    return 'stock-ok';
  }

  getStatusClass(isActive: boolean): string {
    return isActive ? 'status-active' : 'status-inactive';
  }

  getStatusText(isActive: boolean): string {
    return isActive ? 'Activo' : 'Inactivo';
  }
}
