import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { 
  Product, 
  CreateProductRequest, 
  UpdateProductRequest, 
  PagedResult, 
  QueryParams 
} from '../../shared/models/product.model';
import { ApiResponse, ApiError } from '../../shared/models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class ProductService {
  private readonly baseUrl = 'https://localhost:7001/api/products';
  private productsSubject = new BehaviorSubject<Product[]>([]);
  public products$ = this.productsSubject.asObservable();

  constructor(private http: HttpClient) {}

  /**
   * Obtiene una lista paginada de productos con filtros
   */
  getProducts(params: QueryParams = {}): Observable<PagedResult<Product>> {
    let httpParams = new HttpParams();
    
    if (params.pageNumber) httpParams = httpParams.set('pageNumber', params.pageNumber.toString());
    if (params.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());
    if (params.nameFilter) httpParams = httpParams.set('nameFilter', params.nameFilter);
    if (params.categoryFilter) httpParams = httpParams.set('categoryFilter', params.categoryFilter);
    if (params.isActiveFilter !== undefined) httpParams = httpParams.set('isActiveFilter', params.isActiveFilter.toString());
    if (params.sortBy) httpParams = httpParams.set('sortBy', params.sortBy);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);

    return this.http.get<PagedResult<Product>>(this.baseUrl, { params: httpParams })
      .pipe(
        map(response => {
          this.productsSubject.next(response.items);
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Obtiene un producto por su ID
   */
  getProductById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/${id}`)
      .pipe(catchError(this.handleError));
  }

  /**
   * Crea un nuevo producto
   */
  createProduct(product: CreateProductRequest): Observable<Product> {
    return this.http.post<Product>(this.baseUrl, product)
      .pipe(
        map(response => {
          this.refreshProducts();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Actualiza un producto existente
   */
  updateProduct(id: number, product: UpdateProductRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, product)
      .pipe(
        map(response => {
          this.refreshProducts();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Elimina un producto
   */
  deleteProduct(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`)
      .pipe(
        map(response => {
          this.refreshProducts();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Obtiene todas las categorías disponibles
   */
  getCategories(): Observable<string[]> {
    return this.http.get<string[]>(`${this.baseUrl}/categories`)
      .pipe(catchError(this.handleError));
  }

  /**
   * Obtiene el stock actual de un producto
   */
  getProductStock(id: number): Observable<{ productId: number; stock: number }> {
    return this.http.get<{ productId: number; stock: number }>(`${this.baseUrl}/${id}/stock`)
      .pipe(catchError(this.handleError));
  }

  /**
   * Actualiza el stock de un producto
   */
  updateProductStock(id: number, stock: number): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}/stock`, stock)
      .pipe(
        map(response => {
          this.refreshProducts();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Refresca la lista de productos
   */
  private refreshProducts(): void {
    this.getProducts({ pageNumber: 1, pageSize: 10 }).subscribe();
  }

  /**
   * Maneja errores de la API
   */
  private handleError(error: any): Observable<never> {
    console.error('Error en ProductService:', error);
    throw new Error(error.error?.message || 'Error al procesar la solicitud');
  }
}
