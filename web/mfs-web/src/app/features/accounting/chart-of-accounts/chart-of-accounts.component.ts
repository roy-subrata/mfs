import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TreeTableModule } from 'primeng/treetable';

@Component({
  selector: 'mfs-chart-of-accounts',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardModule, ButtonModule, TreeTableModule],
  template: `
    <div class="page-container">
      <div style="display:flex; align-items:center; margin-bottom:16px">
        <h2 style="margin:0; flex:1">Chart of Accounts</h2>
        <p-button label="Add Account" icon="pi pi-plus" />
      </div>
      <p-card>
        <div class="empty-state">
          p-treeTable — Asset / Liability / Equity / Income / Expense hierarchy, debit/credit nature
        </div>
      </p-card>
    </div>`,
})
export class ChartOfAccountsComponent {}
