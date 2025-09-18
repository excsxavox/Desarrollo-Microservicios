import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { Observable, throwError } from 'rxjs';
import { catchError } from 'rxjs/operators';
import { NotificationService } from '../services/notification.service';

@Injectable()
export class ErrorInterceptor implements HttpInterceptor {
  constructor(private notificationService: NotificationService) {}

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    return next.handle(request).pipe(
      catchError((error: HttpErrorResponse) => {
        let errorMessage = 'Ha ocurrido un error inesperado';
        
        if (error.error instanceof ErrorEvent) {
          // Error del lado del cliente
          errorMessage = `Error: ${error.error.message}`;
        } else {
          // Error del lado del servidor
          switch (error.status) {
            case 400:
              errorMessage = 'Solicitud incorrecta. Verifique los datos enviados.';
              break;
            case 401:
              errorMessage = 'No autorizado. Inicie sesión nuevamente.';
              break;
            case 403:
              errorMessage = 'Acceso denegado. No tiene permisos para realizar esta acción.';
              break;
            case 404:
              errorMessage = 'Recurso no encontrado.';
              break;
            case 409:
              errorMessage = 'Conflicto. El recurso ya existe o hay un problema de concurrencia.';
              break;
            case 422:
              errorMessage = 'Datos de validación incorrectos.';
              break;
            case 500:
              errorMessage = 'Error interno del servidor. Intente nuevamente más tarde.';
              break;
            case 503:
              errorMessage = 'Servicio no disponible. Intente nuevamente más tarde.';
              break;
            default:
              errorMessage = `Error ${error.status}: ${error.message}`;
          }
        }

        // Mostrar notificación de error
        this.notificationService.showError('Error', errorMessage);

        return throwError(() => error);
      })
    );
  }
}
