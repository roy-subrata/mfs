import { Component, EventEmitter, Output, ChangeDetectionStrategy, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { DividerModule } from 'primeng/divider';
import { AuthService } from '../../auth/auth.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
  roles?: string[];
}

const NAV_ITEMS: NavItem[] = [
  { label: 'Dashboard',   icon: 'pi-home',        route: '/dashboard' },
  { label: 'Members',     icon: 'pi-users',        route: '/members' },
  { label: 'Loans',       icon: 'pi-credit-card',  route: '/loans' },
  { label: 'Collections', icon: 'pi-receipt',      route: '/collections' },
  { label: 'Savings',     icon: 'pi-wallet',       route: '/savings' },
  { label: 'Accounting',  icon: 'pi-calculator',   route: '/accounting', roles: ['admin', 'accountant'] },
  { label: 'Reporting',   icon: 'pi-chart-bar',    route: '/reporting',  roles: ['admin', 'branch_manager', 'accountant'] },
  { label: 'Settings',    icon: 'pi-cog',          route: '/settings',   roles: ['admin'] },
];

@Component({
  selector: 'mfs-sidebar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, RouterLinkActive, DividerModule],
  template: `
    <div class="brand-bar">
      <i class="pi pi-building brand-icon"></i>
      <div>
        <div class="brand-name">MFS Bangladesh</div>
        <div class="brand-sub">{{ auth.branchCode() || 'Head Office' }}</div>
      </div>
    </div>

    <p-divider [style]="{ margin: 0 }" />

    <nav style="padding: 8px 0; flex: 1">
      @for (item of visibleItems; track item.route) {
        <a class="nav-item"
           [routerLink]="item.route"
           routerLinkActive="active"
           (click)="navClick.emit()">
          <i class="pi {{ item.icon }}"></i>
          {{ item.label }}
        </a>
      }
    </nav>
  `,
})
export class SidebarComponent {
  @Output() navClick = new EventEmitter<void>();
  protected readonly auth = inject(AuthService);

  get visibleItems(): NavItem[] {
    return NAV_ITEMS.filter(item =>
      !item.roles || this.auth.hasAnyRole(...item.roles)
    );
  }
}
