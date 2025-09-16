import { Injectable } from '@angular/core';
import { CanActivate, Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AuthGuard implements CanActivate {
  constructor(private router: Router) {}

  canActivate(): boolean {
    const token = localStorage.getItem('token');
    if (token) {
      // opcionalno provjeri da token nije istekao
      return true;
    } else {
      // nema tokena, preusmjeri na login
      this.router.navigate(['/login']);
      return false;
    }
  }
}