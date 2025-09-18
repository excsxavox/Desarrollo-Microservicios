import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent {
  title = 'Sistema de Gestión de Inventario';
  currentDate = new Date();

  constructor() {
    // Actualizar la fecha cada minuto
    setInterval(() => {
      this.currentDate = new Date();
    }, 60000);
  }
}
