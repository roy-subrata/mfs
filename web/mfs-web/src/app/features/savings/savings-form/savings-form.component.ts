import { Component, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'mfs-savings-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardModule, ButtonModule],
  template: `
    <div class="page-container" style="max-width:700px">
      <div style="display:flex; align-items:center; gap:8px; margin-bottom:16px">
        <p-button icon="pi pi-arrow-left" [text]="true" routerLink="/savings" />
        <h2 style="margin:0">Open Savings Account</h2>
      </div>
      <p-card>
        <div class="empty-state">
          Member picker, account type (Mandatory/Voluntary/DPS/FDR), interest rate
        </div>
      </p-card>
    </div>`,
})
export class SavingsFormComponent {}
