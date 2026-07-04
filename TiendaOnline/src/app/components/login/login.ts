import { Component } from '@angular/core';
//Libreria que me permite usar ngModel en Angular actual (Proyectos standalone)
import { FormsModule } from '@angular/forms';
//Libreria para que funcione ngIf en proyectos standalone
import { CommonModule } from '@angular/common';
//Importamos nuestro servicio de Logueo
import { Auth } from '../../services/auth';
//Libreria para forzar la detección de cambios
import { ChangeDetectorRef } from '@angular/core';
//Libreria que permite la navegación entre rutas (páginas/pages) es decir qué componente se muestra según la URL
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, CommonModule],
  templateUrl: './login.html',
  // styleUrl: './login.css',
  styleUrls: ['./login.css'],
})
export class Login {
  titulo_pagina = 'Inicio de sesión';

  username = '';
  password = '';

  loading = false;
  error: string | null = null;

  constructor(private auth: Auth,
              private cdr: ChangeDetectorRef,
              private router: Router
  ) {

  }

  login() {
    this.loading = true;
    this.error = null;

    const request = {
      usuario: this.username,
      password: this.password,
    };

    this.auth.login(request).subscribe({
      next: (response) => {
        this.loading = false;
        console.log('LOGIN OK:', response);
        // Guardar token
        localStorage.setItem('token', response.token);
        //Guardar usuario
        localStorage.setItem('usuario', JSON.stringify(response.usuario));

        this.auth.startTokenTimer(this.router); // AUTO LOGOUT

        //Navegamos a la página pricipal
        this.router.navigate(['/home']);
      },

      error: (err) => {
        this.loading = false;
        console.error('ERROR LOGIN:', err);
        this.error = err.error?.mensaje || 'Error al iniciar sesión';
        this.cdr.detectChanges(); //fuerza update UI
      },
    });
  }
}
