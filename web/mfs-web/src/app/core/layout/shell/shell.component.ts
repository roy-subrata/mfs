import { Component, ChangeDetectionStrategy, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DrawerModule } from 'primeng/drawer';
import { ToastModule } from 'primeng/toast';
import { SidebarComponent } from '../sidebar/sidebar.component';
import { TopbarComponent } from '../topbar/topbar.component';

@Component({
  selector: 'mfs-shell',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterOutlet, DrawerModule, ToastModule, SidebarComponent, TopbarComponent],
  template: `
    <p-toast position="top-right" />

    <div class="shell-layout">
      <!-- Desktop sidebar — hidden via CSS on mobile -->
      <aside class="shell-sidebar">
        <mfs-sidebar />
      </aside>

      <!-- Mobile slide-out drawer -->
      <p-drawer [(visible)]="drawerOpen" [modal]="true" position="left" [style]="{ width: '240px', padding: 0 }">
        <mfs-sidebar (navClick)="drawerOpen.set(false)" />
      </p-drawer>

      <div class="shell-main">
        <mfs-topbar (menuClick)="drawerOpen.set(true)" />
        <div class="shell-content">
          <router-outlet />
        </div>
      </div>
    </div>
  `,
})
export class ShellComponent {
  protected readonly drawerOpen = signal(false);
}
