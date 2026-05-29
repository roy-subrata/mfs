export interface LoanProduct {
  id: number;
  productCode: string;
  productName: string;
  minAmount: number;
  maxAmount: number;
  flatInterestRate: number;
  serviceChargeRate: number;
  minTenureWeeks: number;
  maxTenureWeeks: number;
  frequency: 'Weekly' | 'Biweekly' | 'Monthly';
  isActive: boolean;
}

export interface LoanAccount {
  id: number;
  loanNo: string;
  memberId: number;
  productId: number;
  productName: string;
  groupId: number;
  centerId: number;
  principalAmount: number;
  flatInterestRate: number;
  serviceCharge: number;
  installmentAmount: number;
  tenureInstallments: number;
  frequency: string;
  status: LoanStatus;
  applicationDate: string;
  approvalDate: string | null;
  disbursementDate: string | null;
  maturityDate: string | null;
  totalRepaid: number;
  outstandingBalance: number;
  installmentsPaid: number;
  rejectionReason: string | null;
  notes: string | null;
}

export type LoanStatus = 'Pending' | 'Approved' | 'Active' | 'Closed' | 'Rejected' | 'WriteOff';

export interface RepaymentSchedule {
  loanNo: string;
  principalAmount: number;
  totalInterest: number;
  totalRepayable: number;
  installmentAmount: number;
  totalInstallments: number;
  paidInstallments: number;
  totalPaid: number;
  outstandingBalance: number;
  lines: ScheduleLine[];
}

export interface ScheduleLine {
  installmentNo: number;
  dueDate: string;
  installmentAmount: number;
  principalPortion: number;
  interestPortion: number;
  isPaid: boolean;
  paidDate: string | null;
  amountPaid: number | null;
}

export interface InstallmentCalculation {
  principal: number;
  flatInterestRate: number;
  tenureInstallments: number;
  frequency: string;
  totalInterest: number;
  totalRepayable: number;
  installmentAmount: number;
  serviceCharge: number;
}

export interface ApplyLoanRequest {
  memberId: number;
  productId: number;
  groupId: number;
  centerId: number;
  principalAmount: number;
  tenureInstallments: number;
  notes?: string;
}
