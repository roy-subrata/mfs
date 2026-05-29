import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'mfs-operational-reports',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardModule, ButtonModule],
  template: `
    <div class="page-container">
      <h2>Operational Reports</h2>
      <div class="card-grid">
        @for (r of reports; track r.name) {
          <p-card>
            <ng-template #header>
              <div style="padding:16px 16px 0; display:flex; align-items:center; gap:10px">
                <i class="pi pi-chart-bar" style="font-size:24px; color:#1565c0"></i>
                <strong>{{ r.name }}</strong>
              </div>
            </ng-template>
            <p-button label="Generate" icon="pi pi-download" [text]="true" />
          </p-card>
        }
      </div>
    </div>`,
})
export class OperationalReportsComponent {
  protected readonly reports = [
    { name: 'Member Summary' },
    { name: 'Collection Summary' },
    { name: 'Disbursement Report' },
    { name: 'Savings Statement' },
    { name: 'Income Statement' },
    { name: 'Balance Sheet' },
  ];
}
