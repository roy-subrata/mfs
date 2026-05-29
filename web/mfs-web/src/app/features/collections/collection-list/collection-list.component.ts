import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'mfs-collection-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardModule, ButtonModule],
  template: `
    <div class="page-container">
      <div style="display:flex; align-items:center; margin-bottom:16px">
        <h2 style="margin:0; flex:1">Collection Sheets</h2>
        <p-button label="Open New Sheet" icon="pi pi-plus" />
      </div>
      <p-card>
        <div class="empty-state">
          Daily collection sheets — draft / submitted / posted status, filtered by center & date
        </div>
      </p-card>
    </div>`,
})
export class CollectionListComponent {}
