import { Component, effect, inject } from '@angular/core';
import { AuthService } from '@auth0/auth0-angular';
import { toSignal } from '@angular/core/rxjs-interop';
import { OrgService } from '../../services/org.service';

@Component({
  selector: 'app-home',
  templateUrl: './home.html',
})
export class HomeComponent {
  private auth = inject(AuthService);
  protected orgService = inject(OrgService);
  protected isAuthenticated = toSignal(this.auth.isAuthenticated$, { initialValue: false });

  constructor() {
    effect(() => {
      if (this.isAuthenticated()) {
        this.orgService.loadMe();
      }
    });
  }

  login() {
    this.auth.loginWithRedirect();
  }

  logout() {
    this.auth.logout({ logoutParams: { returnTo: window.location.origin } });
  }
}
