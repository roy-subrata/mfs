import { Injectable, computed, signal } from '@angular/core';
import { KeycloakService } from 'keycloak-angular';
import { KeycloakProfile } from 'keycloak-js';

export interface UserProfile extends KeycloakProfile {
  tenantId?: string;
  branchCode?: string;
  roles: string[];
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly _profile = signal<UserProfile | null>(null);

  readonly profile = this._profile.asReadonly();
  readonly isLoggedIn = computed(() => !!this._profile());
  readonly tenantId = computed(() => this._profile()?.tenantId ?? '');
  readonly branchCode = computed(() => this._profile()?.branchCode ?? '');
  readonly roles = computed(() => this._profile()?.roles ?? []);

  constructor(private keycloak: KeycloakService) {
    this.loadProfile();
  }

  private async loadProfile(): Promise<void> {
    const isAuthenticated = await this.keycloak.isLoggedIn();
    if (!isAuthenticated) return;

    const base = await this.keycloak.loadUserProfile();
    const token = this.keycloak.getKeycloakInstance().tokenParsed as Record<string, unknown>;

    this._profile.set({
      ...base,
      tenantId: token['tenant_id'] as string,
      branchCode: token['branch_code'] as string,
      roles: this.keycloak.getUserRoles(),
    });
  }

  hasRole(role: string): boolean {
    return this.roles().includes(role);
  }

  hasAnyRole(...roles: string[]): boolean {
    return roles.some(r => this.hasRole(r));
  }

  async getToken(): Promise<string> {
    return this.keycloak.getToken();
  }

  async logout(): Promise<void> {
    await this.keycloak.logout(window.location.origin);
  }
}
