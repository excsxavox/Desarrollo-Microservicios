/**
 * Modelo que representa un producto en el sistema de inventario
 */
export interface Product {
  id: number;
  name: string;
  description?: string;
  category: string;
  imageUrl?: string;
  price: number;
  stock: number;
  createdAt: Date;
  updatedAt?: Date;
  isActive: boolean;
}

/**
 * Modelo para crear un nuevo producto
 */
export interface CreateProductRequest {
  name: string;
  description?: string;
  category: string;
  imageUrl?: string;
  price: number;
  stock: number;
  isActive?: boolean;
}

/**
 * Modelo para actualizar un producto existente
 */
export interface UpdateProductRequest {
  id: number;
  name: string;
  description?: string;
  category: string;
  imageUrl?: string;
  price: number;
  stock: number;
  isActive: boolean;
}

/**
 * Modelo para filtros de productos
 */
export interface ProductFilters {
  nameFilter?: string;
  categoryFilter?: string;
  isActiveFilter?: boolean;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
}

/**
 * Modelo para paginación
 */
export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

/**
 * Modelo para parámetros de consulta
 */
export interface QueryParams {
  pageNumber?: number;
  pageSize?: number;
  nameFilter?: string;
  categoryFilter?: string;
  isActiveFilter?: boolean;
  sortBy?: string;
  sortDirection?: 'asc' | 'desc';
}