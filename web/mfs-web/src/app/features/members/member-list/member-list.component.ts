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
import { debounceTime, distinctUntilChanged } from 'rxjs';
import { MemberService } from '../member.service';
import { Member } from '../member.model';

type TagSeverity = 'success' | 'info' | 'warn' | 'danger' | 'secondary' | 'contrast';

@Component({
  selector: 'mfs-member-list',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [
    RouterLink, ReactiveFormsModule,
    TableModule, InputTextModule, IconFieldModule, InputIconModule,
    SelectModule, ButtonModule, TagModule, CardModule, ProgressBarModule,
  ],
  template: `
    <div class="page-container">
      <!-- Page header -->
      <div style="display:flex; align-items:center; margin-bottom:16px">
        <h2 style="margin:0; flex:1">Members</h2>
        <p-button label="Register Member" icon="pi pi-user-plus" routerLink="new" />
      </div>

      <!-- Filters -->
      <p-card styleClass="mb-4" [style]="{ 'margin-bottom': '16px' }">
        <div style="display:flex; gap:16px; flex-wrap:wrap; align-items:flex-end">
          <p-iconfield style="flex:1; min-width:220px">
            <p-inputicon styleClass="pi pi-search" />
            <input pInputText [formControl]="searchCtrl" placeholder="Search name or code…" class="full-width" />
          </p-iconfield>

          <p-select
            [formControl]="statusCtrl"
            [options]="statusOptions"
            optionLabel="label"
            optionValue="value"
            placeholder="All statuses"
            [style]="{ 'min-width': '160px' }" />
        </div>
      </p-card>

      <!-- Table -->
      <p-card>
        @if (loading()) {
          <p-progressbar mode="indeterminate" [style]="{ height: '3px' }" />
        }

        <p-table
          [value]="members()"
          [lazy]="true"
          [paginator]="true"
          [rows]="pageSize()"
          [totalRecords]="totalCount()"
          [rowsPerPageOptions]="[10, 20, 50]"
          (onLazyLoad)="onLazyLoad($event)"
          [loading]="loading()"
          styleClass="p-datatable-sm p-datatable-striped"
          [tableStyle]="{ 'min-width': '800px' }">

          <ng-template #header>
            <tr>
              <th>Code</th>
              <th>Full Name</th>
              <th>Phone</th>
              <th>NID</th>
              <th>Upazila</th>
              <th>Status</th>
              <th>Join Date</th>
              <th style="width:60px"></th>
            </tr>
          </ng-template>

          <ng-template #body let-m>
            <tr>
              <td>{{ m.memberCode }}</td>
              <td>
                <a [routerLink]="[m.id]" style="color:#1565c0; font-weight:500; text-decoration:none">
                  {{ m.fullName }}
                </a>
              </td>
              <td>{{ m.phone }}</td>
              <td>{{ m.nationalId }}</td>
              <td>{{ m.upazila }}</td>
              <td>
                <p-tag [value]="m.status" [severity]="statusSeverity(m.status)" />
              </td>
              <td>{{ m.joinDate }}</td>
              <td>
                <a pButton icon="pi pi-pencil" [text]="true" [routerLink]="[m.id, 'edit']"></a>
              </td>
            </tr>
          </ng-template>

          <ng-template #emptymessage>
            <tr>
              <td colspan="8" class="empty-state">No members found</td>
            </tr>
          </ng-template>
        </p-table>
      </p-card>
    </div>
  `,
})
export class MemberListComponent implements OnInit {
  private readonly svc = inject(MemberService);

  protected readonly searchCtrl = new FormControl('');
  protected readonly statusCtrl = new FormControl('');
  protected readonly members = signal<Member[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly loading = signal(false);
  protected readonly page = signal(1);
  protected readonly pageSize = signal(20);

  protected readonly statusOptions = [
    { label: 'All statuses', value: '' },
    { label: 'Active',       value: 'Active' },
    { label: 'Inactive',     value: 'Inactive' },
    { label: 'Blacklisted',  value: 'Blacklisted' },
  ];

  ngOnInit(): void {
    this.load();
    this.searchCtrl.valueChanges.pipe(debounceTime(400), distinctUntilChanged())
      .subscribe(() => { this.page.set(1); this.load(); });
    this.statusCtrl.valueChanges
      .subscribe(() => { this.page.set(1); this.load(); });
  }

  protected onLazyLoad(event: { first?: number | null; rows?: number | null }): void {
    this.page.set(Math.floor((event.first ?? 0) / (event.rows ?? 20)) + 1);
    this.pageSize.set(event.rows ?? 20);
    this.load();
  }

  protected statusSeverity(status: string): TagSeverity {
    const map: Record<string, TagSeverity> = {
      Active: 'success', Inactive: 'secondary', Blacklisted: 'danger',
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
      next: r => { this.members.set(r.items); this.totalCount.set(r.totalCount); },
      complete: () => this.loading.set(false),
      error: () => this.loading.set(false),
    });
  }
}
