/*Sirve para agregar el token automaticamente a todas
  nuestras peticiones http del backend 
  y no tener que hacerlo 1 a 1
*/

/*Agregamos nuestro interceptor en nuestro archivo app.config.ts para que nos funcione */

import { HttpInterceptorFn } from '@angular/common/http';

export const authInterceptor: HttpInterceptorFn = (req, next) => {

  const token = localStorage.getItem('token');

  if (token) {

    const clonedRequest = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(clonedRequest);
  }

  return next(req);
};