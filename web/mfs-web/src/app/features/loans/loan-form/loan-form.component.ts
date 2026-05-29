import { DecimalPipe } from '@angular/common';
import {
  Component, ChangeDetectionStrategy, inject, signal, OnInit
} from '@angular/core';
import { Router } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { InputNumberModule } from 'primeng/inputnumber';
import { SelectModule } from 'primeng/select';
import { TextareaModule } from 'primeng/textarea';
import { ButtonModule } from 'primeng/button';
import { FloatLabelModule } from 'primeng/floatlabel';
import { DividerModule } from 'primeng/divider';
import { MessageService } from 'primeng/api';
import { debounceTime, switchMap, filter } from 'rxjs';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl } from '@angular/forms';
import { LoanService } from '../loan.service';
import { InstallmentCalculation, LoanProduct } from '../loan.model';

@Component({
  selector: 'mfs-loan-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    DecimalPipe, ReactiveFormsModule,
    CardModule, InputTextModule, InputNumberModule, SelectModule,
    TextareaModule, ButtonModule, FloatLabelModule, DividerModule,
  ],
  template: `
    <div class="page-container" style="max-width:860px">
      <div style="display:flex; align-items:center; gap:8px; margin-bottom:16px">
        <p-button icon="pi pi-arrow-left" [text]="true" (onClick)="back()" />
        <h2 style="margin:0">New Loan Application</h2>
      </div>

      <form [formGroup]="form" (ngSubmit)="submit()">

        <!-- Loan Details -->
        <p-card header="Loan Details" [style]="{ 'margin-bottom': '16px' }">
          <div class="form-grid">
            <p-floatlabel>
              <p-inputnumber inputId="memberId" formControlName="memberId" class="full-width" [useGrouping]="false" />
              <label for="memberId">Member ID</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-select
                inputId="productId"
                formControlName="productId"
                [options]="products()"
                optionLabel="productName"
                optionValue="id"
                placeholder="Select product"
                class="full-width" />
              <label for="productId">Loan Product</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-inputnumber
                inputId="principalAmount"
                formControlName="principalAmount"
                mode="decimal"
                [minFractionDigits]="2"
                suffix=" BDT"
                class="full-width" />
              <label for="principalAmount">Principal Amount (BDT)</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-inputnumber
                inputId="tenure"
                formControlName="tenureInstallments"
                [useGrouping]="false"
                class="full-width" />
              <label for="tenure">Tenure (installments)</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-inputnumber inputId="groupId" formControlName="groupId" [useGrouping]="false" class="full-width" />
              <label for="groupId">Group (Samiti) ID</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-inputnumber inputId="centerId" formControlName="centerId" [useGrouping]="false" class="full-width" />
              <label for="centerId">Center ID</label>
            </p-floatlabel>

            <p-floatlabel class="form-full">
              <textarea pTextarea inputId="notes" formControlName="notes" rows="2" class="full-width"></textarea>
              <label for="notes">Notes (optional)</label>
            </p-floatlabel>
          </div>
        </p-card>

        <!-- Live Calculation Preview -->
        @if (calc(); as c) {
          <p-card header="Flat-Rate Installment Preview" [style]="{ 'margin-bottom': '16px' }">
            <div style="display:grid; grid-template-columns:repeat(auto-fill,minmax(180px,1fr)); gap:16px">
              <div class="calc-stat">
                <span class="text-muted" style="font-size:12px">Interest Rate</span>
                <span style="font-size:20px; font-weight:700; color:#1b5e20">{{ c.flatInterestRate }}% flat</span>
              </div>
              <div class="calc-stat">
                <span class="text-muted" style="font-size:12px">Total Interest</span>
                <span style="font-size:20px; font-weight:700">{{ c.totalInterest | number:'1.2-2' }} BDT</span>
              </div>
              <div class="calc-stat">
                <span class="text-muted" style="font-size:12px">Total Repayable</span>
                <span style="font-size:20px; font-weight:700">{{ c.totalRepayable | number:'1.2-2' }} BDT</span>
              </div>
              <div class="calc-stat">
                <span class="text-muted" style="font-size:12px">{{ c.frequency }} Installment</span>
                <span style="font-size:24px; font-weight:700; color:#1565c0">{{ c.installmentAmount | number:'1.2-2' }} BDT</span>
              </div>
              <div class="calc-stat">
                <span class="text-muted" style="font-size:12px">Service Charge</span>
                <span style="font-size:20px; font-weight:700">{{ c.serviceCharge | number:'1.2-2' }} BDT</span>
              </div>
            </div>
          </p-card>
        }

        <div style="display:flex; gap:12px; justify-content:flex-end">
          <p-button label="Cancel" [outlined]="true" (onClick)="back()" />
          <p-button label="Submit Application" icon="pi pi-send" type="submit" [loading]="saving()" />
        </div>
      </form>
    </div>
  `,
  styles: [`.calc-stat { display: flex; flex-direction: column; gap: 2px; padding: 8px; }`],
})
export class LoanFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly svc = inject(LoanService);
  private readonly router = inject(Router);
  private readonly toast = inject(MessageService);

  protected readonly saving = signal(false);
  protected readonly products = signal<LoanProduct[]>([]);
  protected readonly calc = signal<InstallmentCalculation | null>(null);

  protected readonly form = this.fb.nonNullable.group({
    memberId:           [0, [Validators.required, Validators.min(1)]],
    productId:          [0, [Validators.required, Validators.min(1)]],
    groupId:            [0, [Validators.required, Validators.min(1)]],
    centerId:           [0, [Validators.required, Validators.min(1)]],
    principalAmount:    [0, [Validators.required, Validators.min(500)]],
    tenureInstallments: [46, [Validators.required, Validators.min(4), Validators.max(104)]],
    notes:              [''],
  });

  ngOnInit(): void {
    this.svc.getProducts().subscribe(p => this.products.set(p));
    this.setupCalculator();
  }

  private setupCalculator(): void {
    // Recalculate live whenever product/principal/tenure changes
    const calc$ = this.form.valueChanges.pipe(
      filter(() => {
        const v = this.form.value;
        return !!(v.productId && v.productId > 0 && v.principalAmount && v.principalAmount > 0 && v.tenureInstallments && v.tenureInstallments > 0);
      }),
      debounceTime(500),
      switchMap(v => this.svc.calculate(v.productId!, v.principalAmount!, v.tenureInstallments!)),
    );
    calc$.subscribe(c => this.calc.set(c));
  }

  protected submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving.set(true);
    const v = this.form.getRawValue();

    this.svc.apply({
      memberId: v.memberId,
      productId: v.productId,
      groupId: v.groupId,
      centerId: v.centerId,
      principalAmount: v.principalAmount,
      tenureInstallments: v.tenureInstallments,
      notes: v.notes || undefined,
    }).subscribe({
      next: r => {
        this.toast.add({ severity: 'success', summary: 'Application Submitted', detail: `Loan ID: ${r.id}` });
        this.router.navigate(['/loans', r.id]);
      },
      error: e => {
        this.toast.add({ severity: 'error', summary: 'Error', detail: e?.error?.error ?? 'Submission failed' });
        this.saving.set(false);
      },
    });
  }

  protected back(): void { this.router.navigate(['/loans']); }
}
