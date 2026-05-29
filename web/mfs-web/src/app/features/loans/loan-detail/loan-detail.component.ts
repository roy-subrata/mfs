import { DecimalPipe } from '@angular/common';
import {
  Component, ChangeDetectionStrategy, inject, signal, OnInit
} from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { TableModule } from 'primeng/table';
import { ProgressBarModule } from 'primeng/progressbar';
import { DividerModule } from 'primeng/divider';
import { DialogModule } from 'primeng/dialog';
import { InputNumberModule } from 'primeng/inputnumber';
import { TooltipModule } from 'primeng/tooltip';
import { MessageService, ConfirmationService } from 'primeng/api';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { FloatLabelModule } from 'primeng/floatlabel';
import { FormsModule } from '@angular/forms';
import { LoanService } from '../loan.service';
import { LoanAccount, LoanStatus, RepaymentSchedule, ScheduleLine } from '../loan.model';

type TagSeverity = 'success' | 'info' | 'warn' | 'danger' | 'secondary' | 'contrast';

@Component({
  selector: 'mfs-loan-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe, RouterLink, FormsModule,
    CardModule, ButtonModule, TagModule, TableModule,
    ProgressBarModule, DividerModule, DialogModule,
    InputNumberModule, TooltipModule, ConfirmDialogModule, FloatLabelModule,
  ],
  template: `
    <p-confirmdialog />

    <div class="page-container" style="max-width:1000px">
      <div style="display:flex; align-items:center; gap:8px; margin-bottom:16px">
        <p-button icon="pi pi-arrow-left" [text]="true" routerLink="/loans" />
        <h2 style="margin:0">Loan Detail</h2>
        <span class="flex-spacer"></span>
        @if (loan(); as l) {
          @if (l.status === 'Pending') {
            <p-button label="Approve" icon="pi pi-check" severity="success" (onClick)="approve(l.id)" class="mr-2" />
            <p-button label="Reject"  icon="pi pi-times" severity="danger"  [outlined]="true" (onClick)="showRejectDialog(l.id)" />
          }
          @if (l.status === 'Approved') {
            <p-button label="Disburse" icon="pi pi-send" severity="info" (onClick)="disburse(l.id)" />
          }
          @if (l.status === 'Active') {
            <p-button label="Record Repayment" icon="pi pi-wallet" (onClick)="repaymentDialogVisible.set(true)" />
          }
        }
      </div>

      @if (loading()) { <p-progressbar mode="indeterminate" [style]="{ height:'3px' }" /> }

      @if (loan(); as l) {
        <!-- Summary card -->
        <p-card [style]="{ 'margin-bottom': '16px' }">
          <ng-template #header>
            <div style="display:flex; align-items:center; gap:16px; padding:20px 20px 0">
              <div>
                <div style="font-size:20px; font-weight:700">{{ l.loanNo }}</div>
                <div class="text-muted">{{ l.productName }}</div>
              </div>
              <span class="flex-spacer"></span>
              <p-tag [value]="l.status" [severity]="statusSeverity(l.status)" [style]="{ 'font-size': '14px' }" />
            </div>
          </ng-template>

          <p-divider />

          <div class="form-grid">
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Member ID</span><span>{{ l.memberId }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Frequency</span><span>{{ l.frequency }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Principal</span><span style="font-weight:600">{{ l.principalAmount | number:'1.2-2' }} BDT</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Interest Rate</span><span>{{ l.flatInterestRate }}% flat p.a.</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Installment</span><span style="font-weight:600; color:#1565c0">{{ l.installmentAmount | number:'1.2-2' }} BDT</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Tenure</span><span>{{ l.tenureInstallments }} installments</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Service Charge</span><span>{{ l.serviceCharge | number:'1.2-2' }} BDT</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Application Date</span><span>{{ l.applicationDate }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Disbursement</span><span>{{ l.disbursementDate ?? '—' }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Maturity</span><span>{{ l.maturityDate ?? '—' }}</span></div>
          </div>

          @if (l.status === 'Active' || l.status === 'Closed') {
            <p-divider />
            <div class="form-grid">
              <div class="detail-field"><span class="text-muted" style="font-size:12px">Installments Paid</span>
                <span style="font-weight:600">{{ l.installmentsPaid }} / {{ l.tenureInstallments }}</span></div>
              <div class="detail-field"><span class="text-muted" style="font-size:12px">Total Paid</span>
                <span style="font-weight:600; color:#2e7d32">{{ l.totalRepaid | number:'1.2-2' }} BDT</span></div>
              <div class="detail-field"><span class="text-muted" style="font-size:12px">Outstanding Balance</span>
                <span style="font-weight:700; font-size:18px; color:{{ l.outstandingBalance > 0 ? '#c62828' : '#2e7d32' }}">
                  {{ l.outstandingBalance | number:'1.2-2' }} BDT
                </span>
              </div>
            </div>
            <!-- Progress bar -->
            <p-divider />
            <div style="margin-top:8px">
              <div class="text-muted" style="font-size:12px; margin-bottom:6px">Repayment progress</div>
              <p-progressbar
                [value]="repaymentProgress(l)"
                [style]="{ height: '12px' }"
                [showValue]="true" />
            </div>
          }

          @if (l.rejectionReason) {
            <p-divider />
            <div style="color:#c62828; font-size:13px">
              <strong>Rejection reason:</strong> {{ l.rejectionReason }}
            </div>
          }
        </p-card>

        <!-- Repayment Schedule -->
        @if (schedule(); as sched) {
          <p-card header="Repayment Schedule">
            <p-table
              [value]="sched.lines"
              styleClass="p-datatable-sm p-datatable-gridlines"
              [scrollable]="true"
              scrollHeight="400px">
              <ng-template #header>
                <tr>
                  <th style="width:60px">#</th>
                  <th>Due Date</th>
                  <th style="text-align:right">Installment</th>
                  <th style="text-align:right">Principal</th>
                  <th style="text-align:right">Interest</th>
                  <th>Status</th>
                  <th>Paid Date</th>
                  <th style="text-align:right">Paid Amount</th>
                </tr>
              </ng-template>
              <ng-template #body let-line>
                <tr [style]="{ background: line.isPaid ? '#f0fdf4' : '' }">
                  <td>{{ line.installmentNo }}</td>
                  <td>{{ line.dueDate }}</td>
                  <td style="text-align:right">{{ line.installmentAmount | number:'1.2-2' }}</td>
                  <td style="text-align:right">{{ line.principalPortion | number:'1.2-2' }}</td>
                  <td style="text-align:right">{{ line.interestPortion | number:'1.2-2' }}</td>
                  <td>
                    <p-tag
                      [value]="line.isPaid ? 'Paid' : 'Pending'"
                      [severity]="line.isPaid ? 'success' : 'warn'" />
                  </td>
                  <td>{{ line.paidDate ?? '—' }}</td>
                  <td style="text-align:right">{{ line.amountPaid != null ? (line.amountPaid | number:'1.2-2') : '—' }}</td>
                </tr>
              </ng-template>
              <ng-template #footer>
                <tr style="font-weight:700; background: var(--p-surface-100)">
                  <td colspan="2">Totals</td>
                  <td style="text-align:right">{{ sched.totalRepayable | number:'1.2-2' }}</td>
                  <td style="text-align:right">{{ sched.principalAmount | number:'1.2-2' }}</td>
                  <td style="text-align:right">{{ sched.totalInterest | number:'1.2-2' }}</td>
                  <td colspan="2"></td>
                  <td style="text-align:right">{{ sched.totalPaid | number:'1.2-2' }}</td>
                </tr>
              </ng-template>
            </p-table>
          </p-card>
        }
      }
    </div>

    <!-- Record Repayment Dialog -->
    <p-dialog
      header="Record Repayment"
      [(visible)]="repaymentDialogVisible"
      [modal]="true"
      [style]="{ width: '400px' }">
      <div style="display:flex; flex-direction:column; gap:16px; padding-top:8px">
        <p-floatlabel>
          <p-inputnumber inputId="repayAmount" [(ngModel)]="repayAmount" mode="decimal" [minFractionDigits]="2" suffix=" BDT" class="full-width" />
          <label for="repayAmount">Amount (BDT)</label>
        </p-floatlabel>
      </div>
      <ng-template #footer>
        <p-button label="Cancel" [outlined]="true" (onClick)="repaymentDialogVisible.set(false)" />
        <p-button label="Confirm" icon="pi pi-check" [loading]="actionLoading()"
                  (onClick)="submitRepayment()" />
      </ng-template>
    </p-dialog>

    <!-- Reject Dialog -->
    <p-dialog
      header="Reject Loan"
      [(visible)]="rejectDialogVisible"
      [modal]="true"
      [style]="{ width: '420px' }">
      <div style="padding-top:8px">
        <p-floatlabel>
          <textarea pTextarea inputId="rejectReason" [(ngModel)]="rejectReason" rows="3" class="full-width"></textarea>
          <label for="rejectReason">Rejection Reason</label>
        </p-floatlabel>
      </div>
      <ng-template #footer>
        <p-button label="Cancel" [outlined]="true" (onClick)="rejectDialogVisible.set(false)" />
        <p-button label="Reject Loan" severity="danger" icon="pi pi-times"
                  [loading]="actionLoading()" (onClick)="submitReject()" />
      </ng-template>
    </p-dialog>
  `,
  styles: [`.detail-field { display: flex; flex-direction: column; gap: 2px; padding: 4px 0; } .mr-2 { margin-right: 8px; }`],
})
export class LoanDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly svc = inject(LoanService);
  private readonly toast = inject(MessageService);
  private readonly confirm = inject(ConfirmationService);

  protected readonly loan = signal<LoanAccount | null>(null);
  protected readonly schedule = signal<RepaymentSchedule | null>(null);
  protected readonly loading = signal(false);
  protected readonly actionLoading = signal(false);

  protected readonly repaymentDialogVisible = signal(false);
  protected readonly rejectDialogVisible = signal(false);
  protected repayAmount = 0;
  protected rejectReason = '';
  private rejectLoanId = 0;

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loading.set(true);
    this.svc.getById(id).subscribe({
      next: l => {
        this.loan.set(l);
        if (l.status === 'Active' || l.status === 'Closed') {
          this.svc.getSchedule(id).subscribe(s => this.schedule.set(s));
        }
      },
      complete: () => this.loading.set(false),
    });
  }

  protected repaymentProgress(l: LoanAccount): number {
    if (l.principalAmount === 0) return 0;
    return Math.round((l.totalRepaid / l.principalAmount) * 100);
  }

  protected statusSeverity(status: LoanStatus): TagSeverity {
    const map: Record<string, TagSeverity> = {
      Pending: 'warn', Approved: 'info', Active: 'success',
      Closed: 'secondary', Rejected: 'danger', WriteOff: 'contrast',
    };
    return map[status] ?? 'info';
  }

  protected approve(id: number): void {
    this.confirm.confirm({
      message: 'Are you sure you want to approve this loan?',
      header: 'Approve Loan',
      icon: 'pi pi-check',
      accept: () => {
        this.actionLoading.set(true);
        this.svc.approve(id).subscribe({
          next: () => { this.toast.add({ severity: 'success', summary: 'Loan Approved' }); this.reload(id); },
          error: e => this.toast.add({ severity: 'error', detail: e?.error?.error }),
          complete: () => this.actionLoading.set(false),
        });
      },
    });
  }

  protected disburse(id: number): void {
    this.confirm.confirm({
      message: 'Disburse this loan? A repayment schedule will be generated.',
      header: 'Disburse Loan',
      icon: 'pi pi-send',
      accept: () => {
        this.actionLoading.set(true);
        this.svc.disburse(id).subscribe({
          next: () => { this.toast.add({ severity: 'success', summary: 'Loan Disbursed' }); this.reload(id); },
          error: e => this.toast.add({ severity: 'error', detail: e?.error?.error }),
          complete: () => this.actionLoading.set(false),
        });
      },
    });
  }

  protected showRejectDialog(id: number): void {
    this.rejectLoanId = id;
    this.rejectReason = '';
    this.rejectDialogVisible.set(true);
  }

  protected submitReject(): void {
    if (!this.rejectReason.trim()) return;
    this.actionLoading.set(true);
    this.svc.reject(this.rejectLoanId, this.rejectReason).subscribe({
      next: () => {
        this.toast.add({ severity: 'warn', summary: 'Loan Rejected' });
        this.rejectDialogVisible.set(false);
        this.reload(this.rejectLoanId);
      },
      error: e => this.toast.add({ severity: 'error', detail: e?.error?.error }),
      complete: () => this.actionLoading.set(false),
    });
  }

  protected submitRepayment(): void {
    const loan = this.loan();
    if (!loan || this.repayAmount <= 0) return;
    this.actionLoading.set(true);
    const today = new Date().toISOString().slice(0, 10);
    this.svc.recordRepayment(loan.id, this.repayAmount, today).subscribe({
      next: () => {
        this.toast.add({ severity: 'success', summary: 'Repayment Recorded', detail: `${this.repayAmount.toLocaleString()} BDT` });
        this.repaymentDialogVisible.set(false);
        this.reload(loan.id);
      },
      error: e => this.toast.add({ severity: 'error', detail: e?.error?.error }),
      complete: () => this.actionLoading.set(false),
    });
  }

  private reload(id: number): void {
    this.svc.getById(id).subscribe(l => {
      this.loan.set(l);
      if (l.status === 'Active' || l.status === 'Closed') {
        this.svc.getSchedule(id).subscribe(s => this.schedule.set(s));
      }
    });
  }
}
