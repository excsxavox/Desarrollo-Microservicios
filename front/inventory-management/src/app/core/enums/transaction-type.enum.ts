/**
 * Enum que define los tipos de transacciones disponibles
 */
export enum TransactionType {
  PURCHASE = 1,
  SALE = 2
}

/**
 * Mapeo de tipos de transacciones a etiquetas legibles
 */
export const TRANSACTION_TYPE_LABELS = {
  [TransactionType.PURCHASE]: 'Compra',
  [TransactionType.SALE]: 'Venta'
} as const;

/**
 * Mapeo de tipos de transacciones a iconos
 */
export const TRANSACTION_TYPE_ICONS = {
  [TransactionType.PURCHASE]: 'fas fa-shopping-cart',
  [TransactionType.SALE]: 'fas fa-cash-register'
} as const;

/**
 * Mapeo de tipos de transacciones a colores
 */
export const TRANSACTION_TYPE_COLORS = {
  [TransactionType.PURCHASE]: '#27ae60',
  [TransactionType.SALE]: '#e74c3c'
} as const;
