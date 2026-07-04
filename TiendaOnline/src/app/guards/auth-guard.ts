/*
  Los guards sirven para proteger mis páginas y 
  que solo se puedan ingresar a ellas los usuarios logueados, sino estan
  logueados, se va a redireccionar automaticamente al login
*/

import { CanActivateFn, Router  } from '@angular/router';
import { inject } from '@angular/core';

export const authGuard: CanActivateFn = (route, state) => {
  const router = inject(Router);

  const token = localStorage.getItem('token');

  if (token) {
    return true;
  }

  router.navigate(['/login']);
  return false;
};
