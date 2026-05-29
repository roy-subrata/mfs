import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService, PagedResult } from '../../core/http/api.service';
import {
  ApplyLoanRequest, InstallmentCalculation,
  LoanAccount, LoanProduct, RepaymentSchedule
} from './loan.model';

@Injectable({ providedIn: 'root' })
export class LoanService {
  private readonly api = inject(ApiService);

  // Products
  getProducts(activeOnly = true): Observable<LoanProduct[]> {
    return this.api.get<LoanProduct[]>('/loan-products', { activeOnly });
  }

  createProduct(cmd: Omit<LoanProduct, 'id' | 'isActive'>): Observable<{ id: number }> {
    return this.api.post<{ id: number }>('/loan-products', cmd);
  }

  // Loans
  list(params: {
    page?: number; pageSize?: number; search?: string;
    memberId?: number; centerId?: number; status?: string;
  } = {}): Observable<PagedResult<LoanAccount>> {
    return this.api.get<PagedResult<LoanAccount>>('/loans', params as Record<string, unknown>);
  }

  getById(id: number): Observable<LoanAccount> {
    return this.api.get<LoanAccount>(`/loans/${id}`);
  }

  getSchedule(id: number): Observable<RepaymentSchedule> {
    return this.api.get<RepaymentSchedule>(`/loans/${id}/schedule`);
  }

  calculate(productId: number, principal: number, tenureInstallments: number): Observable<InstallmentCalculation> {
    return this.api.get<InstallmentCalculation>('/loans/calculate', { productId, principal, tenureInstallments });
  }

  apply(request: ApplyLoanRequest): Observable<{ id: number }> {
    return this.api.post<{ id: number }>('/loans/apply', request);
  }

  approve(id: number): Observable<void> {
    return this.api.post<void>(`/loans/${id}/approve`, {});
  }

  reject(id: number, reason: string): Observable<void> {
    return this.api.post<void>(`/loans/${id}/reject`, { reason });
  }

  disburse(id: number): Observable<void> {
    return this.api.post<void>(`/loans/${id}/disburse`, {});
  }

  recordRepayment(id: number, amount: number, collectionDate: string, reference?: string): Observable<void> {
    return this.api.post<void>(`/loans/${id}/repayment`, { amount, collectionDate, reference });
  }
}
