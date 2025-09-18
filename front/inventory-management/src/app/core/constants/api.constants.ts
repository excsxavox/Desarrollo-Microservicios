/**
 * Constantes para las URLs de la API
 */
export const API_CONSTANTS = {
  BASE_URL: 'https://localhost:7001',
  PRODUCT_SERVICE: {
    BASE_URL: 'https://localhost:7001/api/products',
    ENDPOINTS: {
      GET_PRODUCTS: '',
      GET_PRODUCT_BY_ID: '/{id}',
      CREATE_PRODUCT: '',
      UPDATE_PRODUCT: '/{id}',
      DELETE_PRODUCT: '/{id}',
      GET_CATEGORIES: '/categories',
      GET_PRODUCT_STOCK: '/{id}/stock',
      UPDATE_PRODUCT_STOCK: '/{id}/stock'
    }
  },
  TRANSACTION_SERVICE: {
    BASE_URL: 'https://localhost:7002/api/transactions',
    ENDPOINTS: {
      GET_TRANSACTIONS: '',
      GET_TRANSACTION_BY_ID: '/{id}',
      CREATE_TRANSACTION: '',
      UPDATE_TRANSACTION: '/{id}',
      DELETE_TRANSACTION: '/{id}',
      PROCESS_SALE: '/sale',
      PROCESS_PURCHASE: '/purchase',
      GET_PRODUCT_HISTORY: '/product/{productId}/history'
    }
  }
} as const;

/**
 * Constantes para paginación
 */
export const PAGINATION_CONSTANTS = {
  DEFAULT_PAGE_SIZE: 10,
  MAX_PAGE_SIZE: 100,
  PAGE_SIZE_OPTIONS: [5, 10, 25, 50, 100]
} as const;

/**
 * Constantes para validación
 */
export const VALIDATION_CONSTANTS = {
  PRODUCT: {
    NAME_MAX_LENGTH: 200,
    DESCRIPTION_MAX_LENGTH: 1000,
    CATEGORY_MAX_LENGTH: 100,
    IMAGE_URL_MAX_LENGTH: 500,
    PRICE_MIN: 0.01,
    STOCK_MIN: 0
  },
  TRANSACTION: {
    DETAIL_MAX_LENGTH: 500,
    QUANTITY_MIN: 1,
    UNIT_PRICE_MIN: 0.01
  }
} as const;

/**
 * Constantes para mensajes
 */
export const MESSAGE_CONSTANTS = {
  SUCCESS: {
    PRODUCT_CREATED: 'Producto creado exitosamente',
    PRODUCT_UPDATED: 'Producto actualizado exitosamente',
    PRODUCT_DELETED: 'Producto eliminado exitosamente',
    TRANSACTION_CREATED: 'Transacción creada exitosamente',
    TRANSACTION_UPDATED: 'Transacción actualizada exitosamente',
    TRANSACTION_DELETED: 'Transacción eliminada exitosamente',
    SALE_PROCESSED: 'Venta procesada exitosamente',
    PURCHASE_PROCESSED: 'Compra procesada exitosamente'
  },
  ERROR: {
    REQUIRED_FIELD: 'Este campo es requerido',
    INVALID_FORMAT: 'Formato inválido',
    INSUFFICIENT_STOCK: 'Stock insuficiente para realizar la venta',
    PRODUCT_NOT_FOUND: 'Producto no encontrado',
    TRANSACTION_NOT_FOUND: 'Transacción no encontrada',
    NETWORK_ERROR: 'Error de conexión. Verifique su conexión a internet.',
    SERVER_ERROR: 'Error del servidor. Intente nuevamente más tarde.'
  }
} as const;
