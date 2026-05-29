import { DecimalPipe } from '@angular/common';
import {
  Component, ChangeDetectionStrategy, inject, signal, OnInit
} from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { TableModule } from 'primeng/table';
import { InputTextModule } from 'primeng/inputtext';
import { IconFieldModule } from 'primeng/iconfield';
import { InputIconModule } from 'primeng/inputicon';
import { SelectModule } from 'primeng/select';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { CardModule } from 'primeng/card';
import { ProgressBarModule } from 'primeng/progressbar';
import { TooltipModule } from 'primeng/tooltip';
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { LoanService } from '../loan.service';
import { LoanAccount, LoanStatus } from '../loan.model';

type TagSeverity = 'success' | 'info' | 'warn' | 'danger' | 'secondary' | 'contrast';

@Component({
  selector: 'mfs-loan-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe, RouterLink, ReactiveFormsModule,
    TableModule, InputTextModule, IconFieldModule, InputIconModule,
    SelectModule, ButtonModule, TagModule, CardModule, ProgressBarModule, TooltipModule,
  ],
  template: `
    <div class="page-container">
      <div style="display:flex; align-items:center; margin-bottom:16px">
        <h2 style="margin:0; flex:1">Loan Accounts</h2>
        <p-button label="New Application" icon="pi pi-plus" routerLink="apply" />
      </div>

      <!-- Filters -->
      <p-card [style]="{ 'margin-bottom': '16px' }">
        <div style="display:flex; gap:16px; flex-wrap:wrap; align-items:flex-end">
          <p-iconfield style="flex:1; min-width:200px">
            <p-inputicon styleClass="pi pi-search" />
            <input pInputText [formControl]="searchCtrl" placeholder="Search loan no…" class="full-width" />
          </p-iconfield>

          <p-select
            [formControl]="statusCtrl"
            [options]="statusOptions"
            optionLabel="label" optionValue="value"
            placeholder="All statuses"
            [style]="{ 'min-width': '160px' }" />
        </div>
      </p-card>

      <!-- Table -->
      <p-card>
        @if (loading()) { <p-progressbar mode="indeterminate" [style]="{ height: '3px' }" /> }

        <p-table
          [value]="loans()"
          [lazy]="true"
          [paginator]="true"
          [rows]="pageSize()"
          [totalRecords]="totalCount()"
          [rowsPerPageOptions]="[10,20,50]"
          (onLazyLoad)="onLazyLoad($event)"
          styleClass="p-datatable-sm p-datatable-striped"
          [tableStyle]="{ 'min-width': '900px' }">

          <ng-template #header>
            <tr>
              <th>Loan No</th>
              <th>Product</th>
              <th style="text-align:right">Principal (BDT)</th>
              <th style="text-align:right">Installment</th>
              <th style="text-align:right">Outstanding</th>
              <th>Status</th>
              <th>Applied</th>
              <th>Maturity</th>
              <th style="width:80px"></th>
            </tr>
          </ng-template>

          <ng-template #body let-loan>
            <tr>
              <td>
                <a [routerLink]="[loan.id]" style="color:#1565c0; font-weight:500; text-decoration:none">
                  {{ loan.loanNo }}
                </a>
              </td>
              <td>{{ loan.productName }}</td>
              <td style="text-align:right; font-variant-numeric:tabular-nums">
                {{ loan.principalAmount | number:'1.2-2' }}
              </td>
              <td style="text-align:right; font-variant-numeric:tabular-nums">
                {{ loan.installmentAmount | number:'1.2-2' }}
              </td>
              <td style="text-align:right; font-variant-numeric:tabular-nums"
                  [style.color]="loan.outstandingBalance > 0 ? '#c62828' : '#2e7d32'">
                {{ loan.outstandingBalance | number:'1.2-2' }}
              </td>
              <td>
                <p-tag [value]="loan.status" [severity]="statusSeverity(loan.status)" />
              </td>
              <td>{{ loan.applicationDate }}</td>
              <td>{{ loan.maturityDate ?? '—' }}</td>
              <td>
                <p-button icon="pi pi-eye" [text]="true" [routerLink]="[loan.id]"
                          pTooltip="View detail" tooltipPosition="left" size="small" />
              </td>
            </tr>
          </ng-template>

          <ng-template #emptymessage>
            <tr><td colspan="9" class="empty-state">No loan accounts found</td></tr>
          </ng-template>

          <ng-template #footer>
            <tr style="font-weight:600; background: var(--p-surface-100)">
              <td colspan="2">Total shown</td>
              <td style="text-align:right">{{ totalPrincipal() | number:'1.2-2' }}</td>
              <td></td>
              <td style="text-align:right">{{ totalOutstanding() | number:'1.2-2' }}</td>
              <td colspan="4"></td>
            </tr>
          </ng-template>
        </p-table>
      </p-card>
    </div>
  `,
})
export class LoanListComponent implements OnInit {
  private readonly svc = inject(LoanService);

  protected readonly loans = signal<LoanAccount[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly loading = signal(false);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(20);
  protected readonly searchCtrl = new FormControl('');
  protected readonly statusCtrl = new FormControl('');

  protected readonly statusOptions = [
    { label: 'All statuses', value: '' },
    { label: 'Pending',  value: 'Pending' },
    { label: 'Approved', value: 'Approved' },
    { label: 'Active',   value: 'Active' },
    { label: 'Closed',   value: 'Closed' },
    { label: 'Rejected', value: 'Rejected' },
  ];

  protected readonly totalPrincipal = () =>
    this.loans().reduce((s, l) => s + l.principalAmount, 0);
  protected readonly totalOutstanding = () =>
    this.loans().reduce((s, l) => s + l.outstandingBalance, 0);

  ngOnInit(): void {
    this.load();
    this.searchCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged())
      .subscribe(() => { this.page.set(1); this.load(); });
    this.statusCtrl.valueChanges
      .subscribe(() => { this.page.set(1); this.load(); });
  }

  protected onLazyLoad(e: { first?: number | null; rows?: number | null }): void {
    this.page.set(Math.floor((e.first ?? 0) / (e.rows ?? 20)) + 1);
    this.pageSize.set(e.rows ?? 20);
    this.load();
  }

  protected statusSeverity(status: LoanStatus): TagSeverity {
    const map: Record<string, TagSeverity> = {
      Pending: 'warn', Approved: 'info', Active: 'success',
      Closed: 'secondary', Rejected: 'danger', WriteOff: 'contrast',
    };
    return map[status] ?? 'info';
  }

  private load(): void {
    this.loading.set(true);
    this.svc.list({
      page: this.page(),
      pageSize: this.pageSize(),
      search: this.searchCtrl.value ?? undefined,
      status: this.statusCtrl.value ?? undefined,
    }).subscribe({
      next: r => { this.loans.set(r.items); this.totalCount.set(r.totalCount); },
      complete: () => this.loading.set(false),
      error: () => this.loading.set(false),
    });
  }
}
