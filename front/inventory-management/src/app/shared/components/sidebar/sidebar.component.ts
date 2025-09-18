import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';

interface MenuItem {
  label: string;
  icon: string;
  route: string;
  isActive: boolean;
}

@Component({
  selector: 'app-sidebar',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './sidebar.component.html',
  styleUrls: ['./sidebar.component.scss']
})
export class SidebarComponent {
  isCollapsed = false;
  
  menuItems: MenuItem[] = [
    {
      label: 'Dashboard',
      icon: 'fas fa-tachometer-alt',
      route: '/dashboard',
      isActive: false
    },
    {
      label: 'Productos',
      icon: 'fas fa-boxes',
      route: '/products',
      isActive: false
    },
    {
      label: 'Transacciones',
      icon: 'fas fa-exchange-alt',
      route: '/transactions',
      isActive: false
    },
    {
      label: 'Reportes',
      icon: 'fas fa-chart-bar',
      route: '/reports',
      isActive: false
    },
    {
      label: 'Configuración',
      icon: 'fas fa-cog',
      route: '/settings',
      isActive: false
    }
  ];

  constructor(private router: Router) {
    this.updateActiveMenuItem();
    this.router.events.subscribe(() => {
      this.updateActiveMenuItem();
    });
  }

  toggleSidebar(): void {
    this.isCollapsed = !this.isCollapsed;
  }

  navigateTo(route: string): void {
    this.router.navigate([route]);
  }

  private updateActiveMenuItem(): void {
    const currentRoute = this.router.url;
    this.menuItems.forEach(item => {
      item.isActive = currentRoute.startsWith(item.route);
    });
  }
}
