import { Component, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'mfs-savings-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardModule, ButtonModule],
  template: `
    <div class="page-container">
      <div style="display:flex; align-items:center; margin-bottom:16px">
        <h2 style="margin:0; flex:1">Savings Accounts</h2>
        <p-button label="Open Account" icon="pi pi-plus" routerLink="new" />
      </div>
      <p-card>
        <div class="empty-state">
          Savings accounts — Mandatory / Voluntary / DPS tabs, deposit/withdraw actions
        </div>
      </p-card>
    </div>`,
})
export class SavingsListComponent {}
