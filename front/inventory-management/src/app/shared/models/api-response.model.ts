/**
 * Modelo para respuestas de la API
 */
export interface ApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
  errors?: string[];
}

/**
 * Modelo para respuestas de error
 */
export interface ApiError {
  message: string;
  status: number;
  errors?: string[];
  timestamp: Date;
}

/**
 * Modelo para notificaciones del sistema
 */
export interface Notification {
  id: string;
  type: 'success' | 'error' | 'warning' | 'info';
  title: string;
  message: string;
  duration?: number;
  timestamp: Date;
}

/**
 * Modelo para configuración de la aplicación
 */
export interface AppConfig {
  apiBaseUrl: string;
  productServiceUrl: string;
  transactionServiceUrl: string;
  pageSize: number;
  maxPageSize: number;
}