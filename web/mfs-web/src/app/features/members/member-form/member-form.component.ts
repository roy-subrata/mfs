import {
  Component, ChangeDetectionStrategy, inject, signal, OnInit
} from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CardModule } from 'primeng/card';
import { InputTextModule } from 'primeng/inputtext';
import { TextareaModule } from 'primeng/textarea';
import { SelectModule } from 'primeng/select';
import { DatePickerModule } from 'primeng/datepicker';
import { ButtonModule } from 'primeng/button';
import { FloatLabelModule } from 'primeng/floatlabel';
import { ProgressSpinnerModule } from 'primeng/progressspinner';
import { MessageService } from 'primeng/api';
import { Observable } from 'rxjs';
import { MemberService } from '../member.service';
import { DISTRICTS_BD } from '../member.model';

@Component({
  selector: 'mfs-member-form',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    ReactiveFormsModule,
    CardModule, InputTextModule, TextareaModule, SelectModule,
    DatePickerModule, ButtonModule, FloatLabelModule, ProgressSpinnerModule,
  ],
  template: `
    <div class="page-container" style="max-width: 860px">
      <div style="display:flex; align-items:center; gap:8px; margin-bottom:16px">
        <p-button icon="pi pi-arrow-left" [text]="true" (onClick)="back()" />
        <h2 style="margin:0">{{ isEdit ? 'Edit' : 'Register' }} Member</h2>
      </div>

      <form [formGroup]="form" (ngSubmit)="submit()">

        <!-- Personal Information -->
        <p-card header="Personal Information" styleClass="mb-4" [style]="{ 'margin-bottom': '16px' }">
          <div class="form-grid">
            <p-floatlabel class="form-full">
              <input pInputText id="fullName" formControlName="fullName" class="full-width" />
              <label for="fullName">Full Name</label>
            </p-floatlabel>
            @if (err('fullName', 'required')) {
              <small class="p-error">Full name is required</small>
            }

            <p-floatlabel>
              <input pInputText id="fatherName" formControlName="fatherName" class="full-width" />
              <label for="fatherName">Father's Name</label>
            </p-floatlabel>

            <p-floatlabel>
              <input pInputText id="motherName" formControlName="motherName" class="full-width" />
              <label for="motherName">Mother's Name</label>
            </p-floatlabel>

            <p-floatlabel>
              <input pInputText id="nid" formControlName="nationalId" placeholder="10 or 17 digits" class="full-width" />
              <label for="nid">National ID (NID)</label>
            </p-floatlabel>
            @if (err('nationalId', 'pattern')) {
              <small class="p-error">NID must be 10 or 17 digits</small>
            }

            <p-floatlabel>
              <input pInputText id="phone" formControlName="phone" placeholder="01XXXXXXXXX" class="full-width" />
              <label for="phone">Mobile Number</label>
            </p-floatlabel>
            @if (err('phone', 'pattern')) {
              <small class="p-error">Enter valid BD mobile (01XXXXXXXXX)</small>
            }

            <p-floatlabel>
              <p-datepicker
                inputId="dob"
                formControlName="dateOfBirth"
                dateFormat="yy-mm-dd"
                [maxDate]="maxDob"
                class="full-width" />
              <label for="dob">Date of Birth</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-select
                inputId="gender"
                formControlName="gender"
                [options]="genderOptions"
                optionLabel="label"
                optionValue="value"
                class="full-width" />
              <label for="gender">Gender</label>
            </p-floatlabel>
          </div>
        </p-card>

        <!-- Address -->
        <p-card header="Address" styleClass="mb-4" [style]="{ 'margin-bottom': '16px' }">
          <div class="form-grid">
            <p-floatlabel class="form-full">
              <textarea pTextarea id="address" formControlName="address" rows="2" class="full-width"></textarea>
              <label for="address">Village / Road / Area</label>
            </p-floatlabel>

            <p-floatlabel>
              <input pInputText id="upazila" formControlName="upazila" class="full-width" />
              <label for="upazila">Upazila / Thana</label>
            </p-floatlabel>

            <p-floatlabel>
              <p-select
                inputId="district"
                formControlName="district"
                [options]="districtOptions"
                optionLabel="label"
                optionValue="value"
                [filter]="true"
                filterPlaceholder="Search district…"
                class="full-width" />
              <label for="district">District</label>
            </p-floatlabel>
          </div>
        </p-card>

        <!-- Actions -->
        <div style="display:flex; gap:12px; justify-content:flex-end">
          <p-button label="Cancel" [outlined]="true" (onClick)="back()" />
          <p-button
            [label]="isEdit ? 'Update Member' : 'Register Member'"
            icon="pi pi-check"
            type="submit"
            [loading]="saving()" />
        </div>
      </form>
    </div>
  `,
})
export class MemberFormComponent implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly svc = inject(MemberService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly toast = inject(MessageService);

  protected readonly saving = signal(false);
  protected isEdit = false;
  private editId?: number;

  protected readonly maxDob = new Date(new Date().setFullYear(new Date().getFullYear() - 18));

  protected readonly genderOptions = [
    { label: 'Female', value: 'Female' },
    { label: 'Male',   value: 'Male' },
    { label: 'Other',  value: 'Other' },
  ];

  protected readonly districtOptions = DISTRICTS_BD.map(d => ({ label: d, value: d }));

  protected readonly form = this.fb.nonNullable.group({
    fullName:    ['', [Validators.required, Validators.maxLength(200)]],
    fatherName:  ['', Validators.required],
    motherName:  ['', Validators.required],
    nationalId:  ['', [Validators.required, Validators.pattern(/^\d{10}$|^\d{17}$/)]],
    phone:       ['', [Validators.required, Validators.pattern(/^01[3-9]\d{8}$/)]],
    dateOfBirth: [null as Date | null, Validators.required],
    gender:      ['Female', Validators.required],
    address:     ['', Validators.required],
    upazila:     ['', Validators.required],
    district:    ['', Validators.required],
  });

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id && id !== 'new') {
      this.isEdit = true;
      this.editId = +id;
      this.svc.getById(this.editId).subscribe(m => this.form.patchValue(m as never));
    }
  }

  protected err(field: string, type: string): boolean {
    const ctrl = this.form.get(field);
    return !!(ctrl?.hasError(type) && ctrl.touched);
  }

  protected submit(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    this.saving.set(true);

    const v = this.form.getRawValue();
    const request = {
      ...v,
      dateOfBirth: v.dateOfBirth
        ? (v.dateOfBirth as Date).toISOString().slice(0, 10)
        : '',
      groupId: null,
      centerId: null,
    };

    const obs: Observable<unknown> = this.isEdit
      ? this.svc.update(this.editId!, request)
      : this.svc.register(request);

    obs.subscribe({
      next: () => {
        this.toast.add({ severity: 'success', summary: 'Success', detail: `Member ${this.isEdit ? 'updated' : 'registered'}` });
        this.router.navigate(['/members']);
      },
      error: (e: unknown) => {
        const msg = e instanceof Error ? e.message : (e as { error?: { error?: string } })?.error?.error ?? 'Something went wrong';
        this.toast.add({ severity: 'error', summary: 'Error', detail: msg });
        this.saving.set(false);
      },
    });
  }

  protected back(): void { this.router.navigate(['/members']); }
}
