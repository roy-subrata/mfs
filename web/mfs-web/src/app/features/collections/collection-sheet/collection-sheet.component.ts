import { Component, ChangeDetectionStrategy } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';

@Component({
  selector: 'mfs-collection-sheet',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardModule, ButtonModule, TableModule],
  template: `
    <div class="page-container">
      <div style="display:flex; align-items:center; gap:8px; margin-bottom:16px">
        <p-button icon="pi pi-arrow-left" [text]="true" routerLink="/collections" />
        <h2 style="margin:0">Collection Sheet</h2>
        <span class="flex-spacer"></span>
        <p-button label="Submit" icon="pi pi-send" severity="success" />
      </div>
      <p-card>
        <div class="empty-state">
          Per-member editable row: loan installment + savings deposit; running total footer; post action
        </div>
      </p-card>
    </div>`,
})
export class CollectionSheetComponent {}
