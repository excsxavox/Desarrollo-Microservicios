import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { map, catchError } from 'rxjs/operators';
import { 
  Transaction, 
  CreateTransactionRequest, 
  UpdateTransactionRequest,
  SaleRequest,
  PurchaseRequest,
  PagedResult,
  TransactionQueryParams,
  TransactionType
} from '../../shared/models/transaction.model';
import { ApiResponse, ApiError } from '../../shared/models/api-response.model';

@Injectable({
  providedIn: 'root'
})
export class TransactionService {
  private readonly baseUrl = 'https://localhost:7002/api/transactions';
  private transactionsSubject = new BehaviorSubject<Transaction[]>([]);
  public transactions$ = this.transactionsSubject.asObservable();

  constructor(private http: HttpClient) {}

  /**
   * Obtiene una lista paginada de transacciones con filtros
   */
  getTransactions(params: TransactionQueryParams = {}): Observable<PagedResult<Transaction>> {
    let httpParams = new HttpParams();
    
    if (params.pageNumber) httpParams = httpParams.set('pageNumber', params.pageNumber.toString());
    if (params.pageSize) httpParams = httpParams.set('pageSize', params.pageSize.toString());
    if (params.productId) httpParams = httpParams.set('productId', params.productId.toString());
    if (params.startDate) httpParams = httpParams.set('startDate', params.startDate.toISOString());
    if (params.endDate) httpParams = httpParams.set('endDate', params.endDate.toISOString());
    if (params.type !== undefined) httpParams = httpParams.set('type', params.type.toString());
    if (params.sortBy) httpParams = httpParams.set('sortBy', params.sortBy);
    if (params.sortDirection) httpParams = httpParams.set('sortDirection', params.sortDirection);

    return this.http.get<PagedResult<Transaction>>(this.baseUrl, { params: httpParams })
      .pipe(
        map(response => {
          this.transactionsSubject.next(response.items);
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Obtiene una transacción por su ID
   */
  getTransactionById(id: number): Observable<Transaction> {
    return this.http.get<Transaction>(`${this.baseUrl}/${id}`)
      .pipe(catchError(this.handleError));
  }

  /**
   * Crea una nueva transacción
   */
  createTransaction(transaction: CreateTransactionRequest): Observable<Transaction> {
    return this.http.post<Transaction>(this.baseUrl, transaction)
      .pipe(
        map(response => {
          this.refreshTransactions();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Actualiza una transacción existente
   */
  updateTransaction(id: number, transaction: UpdateTransactionRequest): Observable<any> {
    return this.http.put(`${this.baseUrl}/${id}`, transaction)
      .pipe(
        map(response => {
          this.refreshTransactions();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Elimina una transacción
   */
  deleteTransaction(id: number): Observable<any> {
    return this.http.delete(`${this.baseUrl}/${id}`)
      .pipe(
        map(response => {
          this.refreshTransactions();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Procesa una venta
   */
  processSale(saleRequest: SaleRequest): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.baseUrl}/sale`, saleRequest)
      .pipe(
        map(response => {
          this.refreshTransactions();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Procesa una compra
   */
  processPurchase(purchaseRequest: PurchaseRequest): Observable<Transaction> {
    return this.http.post<Transaction>(`${this.baseUrl}/purchase`, purchaseRequest)
      .pipe(
        map(response => {
          this.refreshTransactions();
          return response;
        }),
        catchError(this.handleError)
      );
  }

  /**
   * Obtiene el historial de transacciones de un producto
   */
  getProductTransactionHistory(
    productId: number, 
    startDate?: Date, 
    endDate?: Date, 
    type?: TransactionType
  ): Observable<Transaction[]> {
    let httpParams = new HttpParams();
    
    if (startDate) httpParams = httpParams.set('startDate', startDate.toISOString());
    if (endDate) httpParams = httpParams.set('endDate', endDate.toISOString());
    if (type !== undefined) httpParams = httpParams.set('type', type.toString());

    return this.http.get<Transaction[]>(`${this.baseUrl}/product/${productId}/history`, { params: httpParams })
      .pipe(catchError(this.handleError));
  }

  /**
   * Refresca la lista de transacciones
   */
  private refreshTransactions(): void {
    this.getTransactions({ pageNumber: 1, pageSize: 10 }).subscribe();
  }

  /**
   * Maneja errores de la API
   */
  private handleError(error: any): Observable<never> {
    console.error('Error en TransactionService:', error);
    throw new Error(error.error?.message || 'Error al procesar la solicitud');
  }
}
