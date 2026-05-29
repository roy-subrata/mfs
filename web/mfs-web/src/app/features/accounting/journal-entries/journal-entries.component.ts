import { Component, ChangeDetectionStrategy } from '@angular/core';
import { CardModule } from 'primeng/card';
import { ButtonModule } from 'primeng/button';
import { TableModule } from 'primeng/table';
import { TagModule } from 'primeng/tag';

@Component({
  selector: 'mfs-journal-entries',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  imports: [CardModule, ButtonModule, TableModule, TagModule],
  template: `
    <div class="page-container">
      <div style="display:flex; align-items:center; margin-bottom:16px">
        <h2 style="margin:0; flex:1">Journal Entries</h2>
        <p-button label="New Entry" icon="pi pi-plus" />
      </div>
      <p-card>
        <div class="empty-state">
          Double-entry journal — voucher no, debit lines, credit lines, balanced check, post action
        </div>
      </p-card>
    </div>`,
})
export class JournalEntriesComponent {}
