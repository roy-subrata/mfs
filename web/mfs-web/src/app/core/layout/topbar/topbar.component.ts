import { Component, EventEmitter, Output, ChangeDetectionStrategy, inject, ViewChild } from '@angular/core';
import { ToolbarModule } from 'primeng/toolbar';
import { ButtonModule } from 'primeng/button';
import { MenuModule } from 'primeng/menu';
import { AvatarModule } from 'primeng/avatar';
import { Menu } from 'primeng/menu';
import { MenuItem } from 'primeng/api';
import { AuthService } from '../../auth/auth.service';

@Component({
  selector: 'mfs-topbar',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [ToolbarModule, ButtonModule, MenuModule, AvatarModule],
  template: `
    <p-toolbar [style]="{ background: '#1b5e20', border: 'none', borderRadius: 0, padding: '0 12px' }">
      <ng-template #start>
        <p-button
          icon="pi pi-bars"
          [text]="true"
          [style]="{ color: '#fff' }"
          (onClick)="menuClick.emit()"
          styleClass="mobile-menu-btn" />
      </ng-template>

      <ng-template #end>
        <div style="display:flex; align-items:center; gap:8px; color:#fff; cursor:pointer"
             (click)="userMenu.toggle($event)">
          <p-avatar
            [label]="initials"
            shape="circle"
            [style]="{ background: '#fff', color: '#1b5e20', 'font-weight': 700 }" />
          <span style="font-size:14px; font-weight:500">{{ auth.profile()?.firstName }}</span>
          <i class="pi pi-angle-down" style="font-size:12px"></i>
        </div>
        <p-menu #userMenu [model]="menuItems" [popup]="true" appendTo="body" />
      </ng-template>
    </p-toolbar>
  `,
})
export class TopbarComponent {
  @Output() menuClick = new EventEmitter<void>();
  @ViewChild('userMenu') userMenu!: Menu;
  protected readonly auth = inject(AuthService);

  get initials(): string {
    const p = this.auth.profile();
    return `${p?.firstName?.[0] ?? ''}${p?.lastName?.[0] ?? ''}`.toUpperCase() || 'U';
  }

  protected readonly menuItems: MenuItem[] = [
    { label: 'My Profile', icon: 'pi pi-user' },
    { separator: true },
    { label: 'Sign out', icon: 'pi pi-sign-out', command: () => this.auth.logout() },
  ];
}
