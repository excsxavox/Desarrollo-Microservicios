/**
 * Enum que define los tipos de transacciones
 */
export enum TransactionType {
  Purchase = 1,
  Sale = 2
}

/**
 * Modelo que representa una transacción en el sistema
 */
export interface Transaction {
  id: number;
  date: Date;
  type: TransactionType;
  productId: number;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  detail?: string;
  createdAt: Date;
  // Campos adicionales para mostrar en la UI
  productName?: string;
  productCategory?: string;
}

/**
 * Modelo para crear una nueva transacción
 */
export interface CreateTransactionRequest {
  date: Date;
  type: TransactionType;
  productId: number;
  quantity: number;
  unitPrice: number;
  detail?: string;
}

/**
 * Modelo para actualizar una transacción existente
 */
export interface UpdateTransactionRequest {
  id: number;
  date: Date;
  type: TransactionType;
  productId: number;
  quantity: number;
  unitPrice: number;
  detail?: string;
}

/**
 * Modelo para solicitud de venta
 */
export interface SaleRequest {
  productId: number;
  quantity: number;
  unitPrice: number;
  detail?: string;
}

/**
 * Modelo para solicitud de compra
 */
export interface PurchaseRequest {
  productId: number;
  quantity: number;
  unitPrice: number;
  detail?: string;
}

/**
 * Modelo para filtros de transacciones
 */
export interface TransactionFilters {
  productId?: number;
  startDate?: Date;
  endDate?: Date;
  type?: TransactionType;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
}

/**
 * Modelo para parámetros de consulta de transacciones
 */
export interface TransactionQueryParams {
  pageNumber?: number;
  pageSize?: number;
  productId?: number;
  startDate?: Date;
  endDate?: Date;
  type?: TransactionType;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
}