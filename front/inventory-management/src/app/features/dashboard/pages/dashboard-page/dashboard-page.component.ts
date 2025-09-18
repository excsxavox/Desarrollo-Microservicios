import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { ProductService } from '../../../../core/services/product.service';
import { TransactionService } from '../../../../core/services/transaction.service';
import { Product } from '../../../../shared/models/product.model';
import { Transaction } from '../../../../shared/models/transaction.model';
import { Observable } from 'rxjs';

interface DashboardStats {
  totalProducts: number;
  totalTransactions: number;
  lowStockProducts: number;
  recentTransactions: Transaction[];
  topProducts: Product[];
}

@Component({
  selector: 'app-dashboard-page',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard-page.component.html',
  styleUrls: ['./dashboard-page.component.scss']
})
export class DashboardPageComponent implements OnInit {
  stats: DashboardStats = {
    totalProducts: 0,
    totalTransactions: 0,
    lowStockProducts: 0,
    recentTransactions: [],
    topProducts: []
  };

  isLoading = true;

  constructor(
    private productService: ProductService,
    private transactionService: TransactionService
  ) {}

  ngOnInit(): void {
    this.loadDashboardData();
  }

  private loadDashboardData(): void {
    this.isLoading = true;
    
    // Cargar estadísticas en paralelo
    Promise.all([
      this.loadProductsStats(),
      this.loadTransactionsStats(),
      this.loadRecentTransactions(),
      this.loadTopProducts()
    ]).finally(() => {
      this.isLoading = false;
    });
  }

  private async loadProductsStats(): Promise<void> {
    try {
      const products = await this.productService.getProducts({ pageSize: 1 }).toPromise();
      this.stats.totalProducts = products?.totalCount || 0;
      
      // Contar productos con stock bajo (menos de 10 unidades)
      const allProducts = await this.productService.getProducts({ pageSize: 1000 }).toPromise();
      this.stats.lowStockProducts = allProducts?.items.filter(p => p.stock < 10).length || 0;
    } catch (error) {
      console.error('Error loading products stats:', error);
    }
  }

  private async loadTransactionsStats(): Promise<void> {
    try {
      const transactions = await this.transactionService.getTransactions({ pageSize: 1 }).toPromise();
      this.stats.totalTransactions = transactions?.totalCount || 0;
    } catch (error) {
      console.error('Error loading transactions stats:', error);
    }
  }

  private async loadRecentTransactions(): Promise<void> {
    try {
      const transactions = await this.transactionService.getTransactions({ 
        pageSize: 5, 
        sortBy: 'Date', 
        sortDirection: 'desc' 
      }).toPromise();
      this.stats.recentTransactions = transactions?.items || [];
    } catch (error) {
      console.error('Error loading recent transactions:', error);
    }
  }

  private async loadTopProducts(): Promise<void> {
    try {
      const products = await this.productService.getProducts({ 
        pageSize: 5, 
        sortBy: 'Stock', 
        sortDirection: 'desc' 
      }).toPromise();
      this.stats.topProducts = products?.items || [];
    } catch (error) {
      console.error('Error loading top products:', error);
    }
  }

  refreshData(): void {
    this.loadDashboardData();
  }

  getTransactionTypeLabel(type: number): string {
    return type === 1 ? 'Compra' : 'Venta';
  }

  getTransactionTypeClass(type: number): string {
    return type === 1 ? 'purchase' : 'sale';
  }
}
