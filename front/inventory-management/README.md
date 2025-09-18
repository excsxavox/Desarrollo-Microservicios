# Sistema de Gestión de Inventario - Frontend

## Descripción

Frontend desarrollado en Angular 17 para el sistema de gestión de inventario. Esta aplicación proporciona una interfaz de usuario moderna y responsiva para la gestión de productos y transacciones.

## Características

### ✅ Funcionalidades Implementadas

- **Dashboard Interactivo**: Vista principal con estadísticas en tiempo real
- **Gestión de Productos**: CRUD completo con validaciones
- **Gestión de Transacciones**: Procesamiento de compras y ventas
- **Filtros Avanzados**: Búsqueda y filtrado dinámico
- **Paginación**: Navegación eficiente de grandes conjuntos de datos
- **Validaciones**: Formularios con validación en tiempo real
- **Notificaciones**: Sistema de alertas y mensajes
- **Responsive Design**: Adaptable a diferentes dispositivos
- **Arquitectura Modular**: Estructura organizada por features

### 🎨 Interfaz de Usuario

- **Diseño Moderno**: Interfaz limpia y profesional
- **Navegación Intuitiva**: Sidebar con menú contextual
- **Componentes Reutilizables**: Biblioteca de componentes compartidos
- **Tema Consistente**: Paleta de colores y tipografía unificada
- **Iconografía**: FontAwesome para iconos consistentes

### 🔧 Arquitectura Técnica

- **Angular 17**: Framework moderno con standalone components
- **TypeScript**: Tipado estático para mayor robustez
- **SCSS**: Preprocesador CSS para estilos avanzados
- **Bootstrap 5**: Framework CSS para componentes base
- **RxJS**: Programación reactiva para manejo de datos
- **HTTP Client**: Comunicación con APIs REST

## Estructura del Proyecto

```
src/
├── app/
│   ├── core/                    # Servicios y funcionalidades centrales
│   │   ├── constants/           # Constantes de la aplicación
│   │   ├── enums/              # Enumeraciones
│   │   ├── interceptors/       # Interceptores HTTP
│   │   └── services/           # Servicios principales
│   ├── features/               # Módulos de funcionalidades
│   │   ├── dashboard/          # Dashboard principal
│   │   ├── products/           # Gestión de productos
│   │   └── transactions/       # Gestión de transacciones
│   ├── shared/                 # Componentes y utilidades compartidas
│   │   ├── components/         # Componentes reutilizables
│   │   ├── directives/         # Directivas personalizadas
│   │   ├── pipes/             # Pipes personalizados
│   │   ├── validators/        # Validadores personalizados
│   │   └── models/            # Modelos de datos
│   ├── app.component.*         # Componente raíz
│   ├── app.config.ts          # Configuración de la aplicación
│   └── app.routes.ts          # Rutas principales
├── assets/                     # Recursos estáticos
├── environments/               # Configuraciones de entorno
├── index.html                 # Página principal
├── main.ts                    # Punto de entrada
└── styles.scss               # Estilos globales
```

## Instalación y Configuración

### Prerrequisitos

- Node.js 18+ 
- npm 9+ o yarn 1.22+
- Angular CLI 17+
- Microservicios backend ejecutándose en puertos 7001 y 7002

### Instalación

1. **Navegar al directorio del proyecto**
   ```bash
   cd front/inventory-management
   ```

2. **Instalar dependencias**
   ```bash
   npm install
   ```

3. **Configurar variables de entorno**
   ```bash
   # Los archivos de entorno ya están configurados
   # Modificar src/environments/environment.ts si es necesario
   ```

4. **Ejecutar en modo desarrollo**
   ```bash
   npm start
   # o
   ng serve
   ```

5. **Abrir en el navegador**
   ```
   http://localhost:4200
   ```

### Verificación de Funcionalidades

Una vez ejecutándose la aplicación, verificar que:

1. **Dashboard** - Muestra estadísticas generales
2. **Productos** - Lista con filtros, paginación y CRUD completo
3. **Transacciones** - Lista con filtros, paginación y procesamiento de ventas/compras
4. **Validaciones** - Formularios con validación en tiempo real
5. **Notificaciones** - Mensajes de éxito/error en operaciones

### Scripts Disponibles

```bash
# Desarrollo
npm start                 # Servidor de desarrollo
ng serve                  # Servidor de desarrollo (alternativo)

# Construcción
npm run build            # Construir para producción
ng build                 # Construir para producción (alternativo)

# Testing
npm test                 # Ejecutar pruebas unitarias
ng test                  # Ejecutar pruebas unitarias (alternativo)

# Linting
ng lint                  # Verificar código con ESLint
```

## Configuración de APIs

### URLs de Microservicios

```typescript
// src/app/core/constants/api.constants.ts
export const API_CONSTANTS = {
  PRODUCT_SERVICE: {
    BASE_URL: 'https://localhost:7001/api/products'
  },
  TRANSACTION_SERVICE: {
    BASE_URL: 'https://localhost:7002/api/transactions'
  }
};
```

### Configuración de CORS

Asegúrate de que los microservicios backend tengan configurado CORS para permitir las peticiones desde el frontend:

```csharp
// En Program.cs de cada microservicio
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

## Características Técnicas

### Validaciones Implementadas

- **Campos Requeridos**: Validación de campos obligatorios
- **Formato de Datos**: Validación de tipos y formatos
- **Stock Disponible**: Validación de stock suficiente para ventas
- **Precios Positivos**: Validación de valores monetarios
- **Longitud de Texto**: Validación de límites de caracteres

### Filtros y Búsqueda

- **Búsqueda por Nombre**: Filtro de productos por nombre
- **Filtro por Categoría**: Filtro de productos por categoría
- **Filtro por Estado**: Filtro por productos activos/inactivos
- **Ordenamiento**: Ordenamiento por múltiples campos
- **Paginación**: Navegación por páginas con control de tamaño

### Componentes Principales

#### Dashboard
- Estadísticas en tiempo real
- Transacciones recientes
- Productos con mayor stock
- Alertas de stock bajo

#### Gestión de Productos
- Lista paginada de productos
- Formulario de creación/edición
- Filtros avanzados
- Validaciones en tiempo real

#### Gestión de Transacciones
- Lista de transacciones
- Procesamiento de ventas
- Procesamiento de compras
- Historial por producto

## Desarrollo

### Estructura de Componentes

Cada feature sigue la estructura:

```
features/[feature-name]/
├── components/          # Componentes específicos del feature
├── pages/              # Páginas principales
├── services/           # Servicios específicos (opcional)
├── models/             # Modelos específicos (opcional)
└── [feature].routes.ts # Rutas del feature
```

### Convenciones de Código

- **Naming**: PascalCase para componentes, camelCase para métodos
- **Archivos**: kebab-case para nombres de archivos
- **Selectores**: prefijo 'app-' para componentes
- **Imports**: Rutas absolutas usando path mapping

### Path Mapping

```typescript
// tsconfig.json
"paths": {
  "@core/*": ["src/app/core/*"],
  "@shared/*": ["src/app/shared/*"],
  "@features/*": ["src/app/features/*"]
}
```

## Despliegue

### Construcción para Producción

```bash
# Construir aplicación
ng build --configuration production

# Los archivos se generan en dist/inventory-management/
```

### Variables de Entorno

```typescript
// src/environments/environment.prod.ts
export const environment = {
  production: true,
  apiBaseUrl: 'https://api.tu-dominio.com',
  productServiceUrl: 'https://api.tu-dominio.com/products',
  transactionServiceUrl: 'https://api.tu-dominio.com/transactions'
};
```

## Troubleshooting

### Problemas Comunes

1. **Error de CORS**
   - Verificar configuración CORS en microservicios
   - Asegurar que las URLs sean correctas

2. **Error de Conexión**
   - Verificar que los microservicios estén ejecutándose
   - Comprobar URLs en constantes de API

3. **Error de Build**
   - Limpiar caché: `ng cache clean`
   - Reinstalar dependencias: `rm -rf node_modules && npm install`

## Contribución

1. Fork del proyecto
2. Crear rama para feature: `git checkout -b feature/nueva-funcionalidad`
3. Commit cambios: `git commit -m 'Agregar nueva funcionalidad'`
4. Push a la rama: `git push origin feature/nueva-funcionalidad`
5. Crear Pull Request

## Licencia

Este proyecto está bajo la Licencia MIT. Ver el archivo `LICENSE` para más detalles.

## Contacto

Para preguntas o soporte, contactar al equipo de desarrollo.
