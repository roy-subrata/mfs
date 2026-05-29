import { Component, ChangeDetectionStrategy, inject, signal, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TagModule } from 'primeng/tag';
import { ProgressBarModule } from 'primeng/progressbar';
import { DividerModule } from 'primeng/divider';
import { MemberService } from '../member.service';
import { Member } from '../member.model';

type TagSeverity = 'success' | 'info' | 'warn' | 'danger' | 'secondary' | 'contrast';

@Component({
  selector: 'mfs-member-detail',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [RouterLink, CardModule, ButtonModule, TagModule, ProgressBarModule, DividerModule],
  template: `
    <div class="page-container" style="max-width:900px">
      <div style="display:flex; align-items:center; gap:8px; margin-bottom:16px">
        <p-button icon="pi pi-arrow-left" [text]="true" routerLink="/members" />
        <h2 style="margin:0">Member Profile</h2>
        <span class="flex-spacer"></span>
        @if (member()) {
          <p-button label="Edit" icon="pi pi-pencil" [outlined]="true"
                    [routerLink]="['/members', member()!.id, 'edit']" />
        }
      </div>

      @if (loading()) { <p-progressbar mode="indeterminate" [style]="{ height: '3px' }" /> }

      @if (member(); as m) {
        <p-card>
          <ng-template #header>
            <div style="display:flex; align-items:center; gap:16px; padding:20px 20px 0">
              <div style="width:56px; height:56px; border-radius:50%; background:#1b5e20; color:#fff;
                          display:flex; align-items:center; justify-content:center; font-size:22px; font-weight:700">
                {{ m.fullName[0] }}
              </div>
              <div>
                <div style="font-size:20px; font-weight:700">{{ m.fullName }}</div>
                <div class="text-muted">{{ m.memberCode }}</div>
              </div>
              <span class="flex-spacer"></span>
              <p-tag [value]="m.status" [severity]="statusSeverity(m.status)" />
            </div>
          </ng-template>

          <p-divider />

          <div class="form-grid">
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Father's Name</span><span>{{ m.fatherName }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Mother's Name</span><span>{{ m.motherName }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">National ID</span><span>{{ m.nationalId }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Phone</span><span>{{ m.phone }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Date of Birth</span><span>{{ m.dateOfBirth }}</span></div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Gender</span><span>{{ m.gender }}</span></div>
            <div class="detail-field form-full">
              <span class="text-muted" style="font-size:12px">Address</span>
              <span>{{ m.address }}, {{ m.upazila }}, {{ m.district }}</span>
            </div>
            <div class="detail-field"><span class="text-muted" style="font-size:12px">Join Date</span><span>{{ m.joinDate }}</span></div>
          </div>
        </p-card>
      }
    </div>
  `,
  styles: [`.detail-field { display: flex; flex-direction: column; gap: 2px; padding: 4px 0; }`],
})
export class MemberDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly svc = inject(MemberService);

  protected readonly member = signal<Member | null>(null);
  protected readonly loading = signal(false);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loading.set(true);
    this.svc.getById(id).subscribe({
      next: m => this.member.set(m),
      complete: () => this.loading.set(false),
    });
  }

  protected statusSeverity(status: string): TagSeverity {
    const map: Record<string, TagSeverity> = {
      Active: 'success', Inactive: 'secondary', Blacklisted: 'danger',
    };
    return map[status] ?? 'info';
  }
}
