import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { OrgService } from '../services/org.service';

export const orgIdInterceptor: HttpInterceptorFn = (req, next) => {
  const orgService = inject(OrgService);
  const orgId = orgService.selectedOrgId();
  if (orgId) {
    return next(req.clone({ setHeaders: { 'X-Org-Id': orgId } }));
  }
  return next(req);
};
