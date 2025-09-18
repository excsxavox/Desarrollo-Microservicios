import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { Subject, takeUntil, debounceTime, distinctUntilChanged } from 'rxjs';
import { TransactionService } from '../../../../core/services/transaction.service';
import { ProductService } from '../../../../core/services/product.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { SaleRequest, TransactionType } from '../../../../shared/models/transaction.model';
import { Product } from '../../../../shared/models/product.model';

@Component({
  selector: 'app-sale-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './sale-form.component.html',
  styleUrls: ['./sale-form.component.scss']
})
export class SaleFormComponent implements OnInit, OnDestroy {
  saleForm: FormGroup;
  isLoading = false;
  isProcessing = false;
  products: Product[] = [];
  selectedProduct: Product | null = null;
  private destroy$ = new Subject<void>();

  constructor(
    private fb: FormBuilder,
    private router: Router,
    private transactionService: TransactionService,
    private productService: ProductService,
    private notificationService: NotificationService
  ) {
    this.saleForm = this.createForm();
  }

  ngOnInit(): void {
    this.loadProducts();
    this.setupFormSubscriptions();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      productId: ['', [Validators.required]],
      quantity: ['', [
        Validators.required,
        Validators.min(1),
        Validators.pattern(/^\d+$/)
      ]],
      unitPrice: ['', [
        Validators.required,
        Validators.min(0.01),
        Validators.pattern(/^\d+(\.\d{1,2})?$/)
      ]],
      detail: ['', [
        Validators.maxLength(500)
      ]]
    });
  }

  private setupFormSubscriptions(): void {
    // Observar cambios en el producto seleccionado
    this.saleForm.get('productId')?.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe(productId => {
        if (productId) {
          this.loadProductDetails(productId);
        } else {
          this.selectedProduct = null;
          this.updateFormValidators();
        }
      });

    // Observar cambios en la cantidad para validar stock
    this.saleForm.get('quantity')?.valueChanges
      .pipe(
        debounceTime(300),
        distinctUntilChanged(),
        takeUntil(this.destroy$)
      )
      .subscribe(() => {
        this.updateFormValidators();
      });

    // Observar cambios en el precio unitario para mostrar total
    this.saleForm.get('unitPrice')?.valueChanges
      .pipe(takeUntil(this.destroy$))
      .subscribe(() => {
        // El cálculo del total se hace en el template
      });
  }

  private loadProducts(): void {
    this.isLoading = true;
    this.productService.getProducts({ 
      pageSize: 1000, 
      isActiveFilter: true // Solo productos activos
    }).subscribe({
      next: (result) => {
        this.products = result.items.filter(product => product.stock > 0);
        this.isLoading = false;
      },
      error: (error) => {
        console.error('Error loading products:', error);
        this.notificationService.showError(
          'Error',
          'No se pudieron cargar los productos. Por favor, intente nuevamente.'
        );
        this.isLoading = false;
      }
    });
  }

  private loadProductDetails(productId: number): void {
    this.productService.getProductById(productId).subscribe({
      next: (product) => {
        this.selectedProduct = product;
        this.updateFormValidators();
        
        // Si el producto tiene stock, sugerir el precio actual
        if (product.stock > 0 && !this.saleForm.get('unitPrice')?.value) {
          this.saleForm.patchValue({
            unitPrice: product.price
          });
        }
      },
      error: (error) => {
        console.error('Error loading product details:', error);
        this.selectedProduct = null;
      }
    });
  }

  private updateFormValidators(): void {
    const quantityControl = this.saleForm.get('quantity');
    const maxStock = this.selectedProduct?.stock || 0;

    if (quantityControl) {
      // Actualizar validadores de cantidad
      quantityControl.setValidators([
        Validators.required,
        Validators.min(1),
        Validators.max(maxStock),
        Validators.pattern(/^\d+$/)
      ]);
      quantityControl.updateValueAndValidity();
    }
  }

  onSubmit(): void {
    if (this.saleForm.invalid) {
      this.markFormGroupTouched();
      this.notificationService.showWarning(
        'Formulario Inválido',
        'Por favor, complete todos los campos requeridos correctamente.'
      );
      return;
    }

    if (!this.selectedProduct) {
      this.notificationService.showError(
        'Error',
        'Por favor, seleccione un producto válido.'
      );
      return;
    }

    // Validación adicional de stock
    const quantity = +this.saleForm.get('quantity')?.value;
    if (quantity > this.selectedProduct.stock) {
      this.notificationService.showError(
        'Stock Insuficiente',
        `No hay suficiente stock. Disponible: ${this.selectedProduct.stock} unidades.`
      );
      return;
    }

    this.processSale();
  }

  private processSale(): void {
    this.isProcessing = true;
    const formValue = this.saleForm.value;

    const saleRequest: SaleRequest = {
      productId: +formValue.productId,
      quantity: +formValue.quantity,
      unitPrice: +formValue.unitPrice,
      detail: formValue.detail?.trim() || undefined
    };

    this.transactionService.processSale(saleRequest).subscribe({
      next: (transaction) => {
        this.notificationService.showSuccess(
          'Venta Procesada',
          `La venta de ${transaction.quantity} unidades ha sido procesada exitosamente por ${this.formatCurrency(transaction.totalPrice)}.`
        );
        this.router.navigate(['/transactions']);
      },
      error: (error) => {
        console.error('Error processing sale:', error);
        this.isProcessing = false;
        
        // Mostrar mensaje específico si es error de stock
        if (error.message?.includes('stock') || error.message?.includes('insuficiente')) {
          this.notificationService.showError(
            'Stock Insuficiente',
            'No hay suficiente stock para realizar esta venta. Verifique la cantidad disponible.'
          );
        }
      }
    });
  }

  private markFormGroupTouched(): void {
    Object.keys(this.saleForm.controls).forEach(key => {
      const control = this.saleForm.get(key);
      control?.markAsTouched();
    });
  }

  onCancel(): void {
    this.router.navigate(['/transactions']);
  }

  // Getters para validaciones
  get productId() { return this.saleForm.get('productId'); }
  get quantity() { return this.saleForm.get('quantity'); }
  get unitPrice() { return this.saleForm.get('unitPrice'); }
  get detail() { return this.saleForm.get('detail'); }

  // Métodos de validación
  hasError(fieldName: string): boolean {
    const field = this.saleForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  getErrorMessage(fieldName: string): string {
    const field = this.saleForm.get(fieldName);
    if (!field || !field.errors || !field.touched) return '';

    const errors = field.errors;
    const maxStock = this.selectedProduct?.stock || 0;
    
    if (errors['required']) return 'Este campo es requerido';
    if (errors['min']) return `Valor mínimo: ${errors['min'].min}`;
    if (errors['max']) {
      if (fieldName === 'quantity' && maxStock > 0) {
        return `Máximo disponible: ${maxStock} unidades`;
      }
      return `Valor máximo: ${errors['max'].max}`;
    }
    if (errors['pattern']) {
      switch (fieldName) {
        case 'quantity':
          return 'Solo se permiten números enteros';
        case 'unitPrice':
          return 'Formato inválido. Use números con máximo 2 decimales';
        default:
          return 'Formato inválido';
      }
    }
    if (errors['maxlength']) return `Máximo ${errors['maxlength'].requiredLength} caracteres`;
    
    return 'Campo inválido';
  }

  // Utilidades
  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('es-ES', {
      style: 'currency',
      currency: 'USD'
    }).format(amount);
  }

  getTotalPrice(): number {
    const quantity = +this.saleForm.get('quantity')?.value || 0;
    const unitPrice = +this.saleForm.get('unitPrice')?.value || 0;
    return quantity * unitPrice;
  }

  getAvailableStock(): number {
    return this.selectedProduct?.stock || 0;
  }

  getStockStatusClass(): string {
    const stock = this.getAvailableStock();
    if (stock === 0) return 'stock-zero';
    if (stock < 10) return 'stock-low';
    return 'stock-ok';
  }

  getStockStatusText(): string {
    const stock = this.getAvailableStock();
    if (stock === 0) return 'Sin stock';
    if (stock < 10) return 'Stock bajo';
    return 'Stock disponible';
  }

  canProcessSale(): boolean {
    const quantity = +this.saleForm.get('quantity')?.value || 0;
    const availableStock = this.getAvailableStock();
    return this.saleForm.valid && quantity > 0 && quantity <= availableStock;
  }
}
