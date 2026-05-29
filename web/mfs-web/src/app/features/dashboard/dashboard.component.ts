import { DatePipe } from '@angular/common';
import { Component, ChangeDetectionStrategy, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { AuthService } from '../../core/auth/auth.service';

interface DashCard {
  title: string;
  subtitle: string;
  icon: string;
  route: string;
  color: string;
}

@Component({
  selector: 'mfs-dashboard',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [DatePipe, RouterLink, CardModule, ButtonModule],
  template: `
    <div class="page-container">
      <h2 style="margin-bottom: 4px">
        Welcome, {{ auth.profile()?.firstName ?? 'User' }}
      </h2>
      <p class="text-muted" style="margin-bottom: 24px">
        Branch: <strong>{{ auth.branchCode() || 'Head Office' }}</strong>
        &nbsp;|&nbsp; {{ today | date:'fullDate' }}
      </p>

      <div class="card-grid">
        @for (card of cards; track card.route) {
          <a [routerLink]="card.route" style="text-decoration:none">
            <p-card styleClass="dash-card" [style]="{ 'border-top': '4px solid ' + card.color, cursor: 'pointer' }">
              <ng-template #header>
                <div style="padding: 16px 16px 0; display:flex; align-items:center; gap:12px">
                  <i class="pi {{ card.icon }}" [style]="{ 'font-size': '28px', color: card.color }"></i>
                  <div>
                    <div style="font-weight:700; font-size:16px">{{ card.title }}</div>
                    <div class="text-muted" style="font-size:13px">{{ card.subtitle }}</div>
                  </div>
                </div>
              </ng-template>
            </p-card>
          </a>
        }
      </div>
    </div>
  `,
  styles: [`.dash-card:hover { box-shadow: 0 4px 20px rgba(0,0,0,.12); transition: box-shadow .2s; }`],
})
export class DashboardComponent {
  protected readonly auth = inject(AuthService);
  protected readonly today = new Date();

  protected readonly cards: DashCard[] = [
    { title: 'Members',     subtitle: 'Active samiti members',   icon: 'pi-users',       route: '/members',     color: '#1565c0' },
    { title: 'Loans',       subtitle: 'Active loan accounts',    icon: 'pi-credit-card', route: '/loans',       color: '#2e7d32' },
    { title: 'Collections', subtitle: "Today's collections",     icon: 'pi-receipt',     route: '/collections', color: '#6a1b9a' },
    { title: 'Savings',     subtitle: 'Savings accounts',        icon: 'pi-wallet',      route: '/savings',     color: '#00695c' },
    { title: 'Accounting',  subtitle: 'Chart of accounts & GL',  icon: 'pi-calculator',  route: '/accounting',  color: '#e65100' },
    { title: 'Reporting',   subtitle: 'MRA & operational',       icon: 'pi-chart-bar',   route: '/reporting',   color: '#c62828' },
  ];
}
