import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent } from '@angular/common/http';
import { Observable } from 'rxjs';
import { finalize } from 'rxjs/operators';

@Injectable()
export class LoadingInterceptor implements HttpInterceptor {
  private activeRequests = 0;

  intercept(request: HttpRequest<any>, next: HttpHandler): Observable<HttpEvent<any>> {
    this.activeRequests++;
    
    // Aquí podrías mostrar un spinner global si lo deseas
    // Por ahora solo manejamos el contador de requests activos
    
    return next.handle(request).pipe(
      finalize(() => {
        this.activeRequests--;
        // Aquí podrías ocultar el spinner cuando activeRequests === 0
      })
    );
  }

  getActiveRequestsCount(): number {
    return this.activeRequests;
  }

  isLoading(): boolean {
    return this.activeRequests > 0;
  }
}
