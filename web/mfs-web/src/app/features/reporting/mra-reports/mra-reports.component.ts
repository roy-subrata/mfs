import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'mfs-mra-reports',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardModule, ButtonModule],
  template: `
    <div class="page-container">
      <h2>MRA Reports</h2>
      <div class="card-grid">
        @for (r of reports; track r.name) {
          <p-card>
            <ng-template #header>
              <div style="padding:16px 16px 0; display:flex; align-items:center; gap:10px">
                <i class="pi pi-file-pdf" style="font-size:24px; color:#c62828"></i>
                <strong>{{ r.name }}</strong>
              </div>
            </ng-template>
            <p-button label="Generate" icon="pi pi-download" [text]="true" severity="danger" />
          </p-card>
        }
      </div>
    </div>`,
})
export class MraReportsComponent {
  protected readonly reports = [
    { name: 'CIB Report' },
    { name: 'Portfolio at Risk (PAR)' },
    { name: 'Disbursement Summary' },
    { name: 'Repayment Schedule' },
  ];
}
