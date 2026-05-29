import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CardModule } from 'primeng/card';

@Component({
  selector: 'mfs-settings',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardModule],
  template: `
    <div class="page-container">
      <h2>Settings</h2>
      <p-card>
        <div class="empty-state">
          Branch configuration, user management (Keycloak proxy), loan products, roles
        </div>
      </p-card>
    </div>`,
})
export class SettingsComponent {}
