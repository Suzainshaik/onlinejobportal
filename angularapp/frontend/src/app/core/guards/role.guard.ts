import { Injectable } from '@angular/core';
import { CanActivate, ActivatedRouteSnapshot, Router, RouterStateSnapshot, UrlTree } from '@angular/router';
import { AuthService } from '../../services/auth.service';

@Injectable({ providedIn: 'root' })
export class RoleGuard implements CanActivate {
  constructor(private auth: AuthService, private router: Router) {}

  canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean | UrlTree {
    const requiredRoles = route.data['roles'] as string[] | undefined;
    const userRole = this.auth.getRole();

    if (!this.auth.isAuthenticated()) {
      return this.router.parseUrl('/login');
    }

    if (!requiredRoles || requiredRoles.length === 0) {
      return true;
    }

    if (userRole && requiredRoles.includes(userRole)) {
      return true;
    }

    return this.router.parseUrl('/');
  }
}
