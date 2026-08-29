import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../environments/environment';

export interface MeUser {
  id: string;
  email: string;
  displayName: string;
}

export interface OrgMembership {
  orgId: string;
  orgName: string;
  role: string;
  joinedAt: string;
}

interface MeResponse {
  user: MeUser;
  orgs: OrgMembership[];
}

@Injectable({ providedIn: 'root' })
export class OrgService {
  private http = inject(HttpClient);

  user = signal<MeUser | null>(null);
  orgs = signal<OrgMembership[]>([]);
  selectedOrgId = signal<string | null>(null);

  loadMe() {
    this.http
      .get<{ data: MeResponse }>(`${environment.apiUrl}/me`)
      .subscribe((res) => {
        this.user.set(res.data.user);
        this.orgs.set(res.data.orgs);
        if (res.data.orgs.length === 1) {
          this.selectedOrgId.set(res.data.orgs[0].orgId);
        }
      });
  }

  selectOrg(id: string) {
    this.selectedOrgId.set(id);
  }
}
