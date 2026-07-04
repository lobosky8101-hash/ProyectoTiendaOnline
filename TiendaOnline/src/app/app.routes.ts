import { Routes } from '@angular/router';
import { Login } from './components/login/login';
import { Home } from './components/home/home';
//Protejemos nuestras rutas con los guards
import { authGuard } from './guards/auth-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'home',component: Home, canActivate: [authGuard]}
];
