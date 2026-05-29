import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ApiService, PagedResult } from '../../core/http/api.service';
import { Member, RegisterMemberRequest } from './member.model';

@Injectable({ providedIn: 'root' })
export class MemberService {
  private readonly api = inject(ApiService);

  list(params: {
    page?: number;
    pageSize?: number;
    search?: string;
    groupId?: number;
    centerId?: number;
    status?: string;
  } = {}): Observable<PagedResult<Member>> {
    return this.api.get<PagedResult<Member>>('/members', params as Record<string, unknown>);
  }

  getById(id: number): Observable<Member> {
    return this.api.get<Member>(`/members/${id}`);
  }

  register(request: RegisterMemberRequest): Observable<{ id: number }> {
    return this.api.post<{ id: number }>('/members', request);
  }

  update(id: number, request: Partial<RegisterMemberRequest>): Observable<void> {
    return this.api.put<void>(`/members/${id}`, request);
  }
}
