import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { Subject, takeUntil } from 'rxjs';
import { ProductService } from '../../../../core/services/product.service';
import { NotificationService } from '../../../../core/services/notification.service';
import { Product, CreateProductRequest, UpdateProductRequest } from '../../../../shared/models/product.model';

@Component({
  selector: 'app-product-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterModule],
  templateUrl: './product-form.component.html',
  styleUrls: ['./product-form.component.scss']
})
export class ProductFormComponent implements OnInit, OnDestroy {
  productForm: FormGroup;
  isEditMode = false;
  isLoading = false;
  isSaving = false;
  productId: number | null = null;
  categories: string[] = [];
  private destroy$ = new Subject<void>();

  constructor(
    private fb: FormBuilder,
    private route: ActivatedRoute,
    private router: Router,
    private productService: ProductService,
    private notificationService: NotificationService
  ) {
    this.productForm = this.createForm();
  }

  ngOnInit(): void {
    this.loadCategories();
    this.checkEditMode();
  }

  ngOnDestroy(): void {
    this.destroy$.next();
    this.destroy$.complete();
  }

  private createForm(): FormGroup {
    return this.fb.group({
      name: ['', [
        Validators.required,
        Validators.minLength(2),
        Validators.maxLength(200),
        Validators.pattern(/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\d\-_.,()]+$/)
      ]],
      description: ['', [
        Validators.maxLength(1000)
      ]],
      category: ['', [
        Validators.required,
        Validators.minLength(2),
        Validators.maxLength(100),
        Validators.pattern(/^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\d\-_]+$/)
      ]],
      imageUrl: ['', [
        Validators.maxLength(500),
        Validators.pattern(/^https?:\/\/.+\.(jpg|jpeg|png|gif|webp)(\?.*)?$/i)
      ]],
      price: ['', [
        Validators.required,
        Validators.min(0.01),
        Validators.max(999999.99),
        Validators.pattern(/^\d+(\.\d{1,2})?$/)
      ]],
      stock: ['', [
        Validators.required,
        Validators.min(0),
        Validators.max(999999),
        Validators.pattern(/^\d+$/)
      ]],
      isActive: [true]
    });
  }

  private checkEditMode(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.productId = +id;
      this.loadProduct();
    }
  }

  private loadProduct(): void {
    if (!this.productId) return;

    this.isLoading = true;
    this.productService.getProductById(this.productId)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (product) => {
          this.populateForm(product);
          this.isLoading = false;
        },
        error: (error) => {
          console.error('Error loading product:', error);
          this.notificationService.showError(
            'Error',
            'No se pudo cargar el producto. Por favor, intente nuevamente.'
          );
          this.isLoading = false;
          this.router.navigate(['/products']);
        }
      });
  }

  private populateForm(product: Product): void {
    this.productForm.patchValue({
      name: product.name,
      description: product.description || '',
      category: product.category,
      imageUrl: product.imageUrl || '',
      price: product.price,
      stock: product.stock,
      isActive: product.isActive
    });
  }

  private loadCategories(): void {
    this.productService.getCategories()
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (categories) => {
          this.categories = categories;
        },
        error: (error) => {
          console.error('Error loading categories:', error);
        }
      });
  }

  onSubmit(): void {
    if (this.productForm.invalid) {
      this.markFormGroupTouched();
      this.notificationService.showWarning(
        'Formulario Inválido',
        'Por favor, complete todos los campos requeridos correctamente.'
      );
      return;
    }

    this.isSaving = true;
    const formValue = this.productForm.value;

    if (this.isEditMode && this.productId) {
      this.updateProduct(formValue);
    } else {
      this.createProduct(formValue);
    }
  }

  private createProduct(formValue: any): void {
    const createRequest: CreateProductRequest = {
      name: formValue.name.trim(),
      description: formValue.description?.trim() || undefined,
      category: formValue.category.trim(),
      imageUrl: formValue.imageUrl?.trim() || undefined,
      price: +formValue.price,
      stock: +formValue.stock,
      isActive: formValue.isActive
    };

    this.productService.createProduct(createRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: (product) => {
          this.notificationService.showSuccess(
            'Producto Creado',
            `El producto "${product.name}" ha sido creado exitosamente.`
          );
          this.router.navigate(['/products']);
        },
        error: (error) => {
          console.error('Error creating product:', error);
          this.isSaving = false;
        }
      });
  }

  private updateProduct(formValue: any): void {
    if (!this.productId) return;

    const updateRequest: UpdateProductRequest = {
      id: this.productId,
      name: formValue.name.trim(),
      description: formValue.description?.trim() || undefined,
      category: formValue.category.trim(),
      imageUrl: formValue.imageUrl?.trim() || undefined,
      price: +formValue.price,
      stock: +formValue.stock,
      isActive: formValue.isActive
    };

    this.productService.updateProduct(this.productId, updateRequest)
      .pipe(takeUntil(this.destroy$))
      .subscribe({
        next: () => {
          this.notificationService.showSuccess(
            'Producto Actualizado',
            `El producto "${updateRequest.name}" ha sido actualizado exitosamente.`
          );
          this.router.navigate(['/products']);
        },
        error: (error) => {
          console.error('Error updating product:', error);
          this.isSaving = false;
        }
      });
  }

  private markFormGroupTouched(): void {
    Object.keys(this.productForm.controls).forEach(key => {
      const control = this.productForm.get(key);
      control?.markAsTouched();
    });
  }

  onCancel(): void {
    this.router.navigate(['/products']);
  }

  // Getters para validaciones
  get name() { return this.productForm.get('name'); }
  get description() { return this.productForm.get('description'); }
  get category() { return this.productForm.get('category'); }
  get imageUrl() { return this.productForm.get('imageUrl'); }
  get price() { return this.productForm.get('price'); }
  get stock() { return this.productForm.get('stock'); }
  get isActive() { return this.productForm.get('isActive'); }

  // Métodos de validación
  hasError(fieldName: string): boolean {
    const field = this.productForm.get(fieldName);
    return !!(field && field.invalid && field.touched);
  }

  getErrorMessage(fieldName: string): string {
    const field = this.productForm.get(fieldName);
    if (!field || !field.errors || !field.touched) return '';

    const errors = field.errors;
    
    if (errors['required']) return 'Este campo es requerido';
    if (errors['minlength']) return `Mínimo ${errors['minlength'].requiredLength} caracteres`;
    if (errors['maxlength']) return `Máximo ${errors['maxlength'].requiredLength} caracteres`;
    if (errors['min']) return `Valor mínimo: ${errors['min'].min}`;
    if (errors['max']) return `Valor máximo: ${errors['max'].max}`;
    if (errors['pattern']) {
      switch (fieldName) {
        case 'name':
        case 'category':
          return 'Solo se permiten letras, números, espacios y guiones';
        case 'imageUrl':
          return 'Debe ser una URL válida de imagen (jpg, png, gif, webp)';
        case 'price':
          return 'Formato inválido. Use números con máximo 2 decimales';
        case 'stock':
          return 'Solo se permiten números enteros';
        default:
          return 'Formato inválido';
      }
    }
    
    return 'Campo inválido';
  }

  getPageTitle(): string {
    return this.isEditMode ? 'Editar Producto' : 'Crear Nuevo Producto';
  }

  getSubmitButtonText(): string {
    if (this.isSaving) {
      return this.isEditMode ? 'Actualizando...' : 'Creando...';
    }
    return this.isEditMode ? 'Actualizar Producto' : 'Crear Producto';
  }

  getSubmitButtonIcon(): string {
    if (this.isSaving) {
      return 'fas fa-spinner fa-spin';
    }
    return this.isEditMode ? 'fas fa-save' : 'fas fa-plus';
  }
}
