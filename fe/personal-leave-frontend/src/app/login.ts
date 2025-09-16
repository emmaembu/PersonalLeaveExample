import { Component,Inject } from '@angular/core';
import {FormsModule} from '@angular/forms';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule, withFetch } from '@angular/common/http';
import { Routes} from '@angular/router';
import { Router } from '@angular/router';
import { ENV } from './env.token';
import { LoginResponse } from './loginresponse';

@Component({
  standalone : true,
  selector: 'app-login',
  imports: [CommonModule,
    FormsModule,
    HttpClientModule
  ],
  templateUrl: './login.html'
})
export class LoginComponent {
username = '';
password='';
error='';

constructor(private router: Router, private http: HttpClient,@Inject(ENV) private env : any){}

login(){
  const url =  `${this.env.apiUrl}/Auth/login`;
  this.http.post<LoginResponse>(url, {
  username: this.username,
  password: this.password
}).subscribe({
    next:(res) => {
  if (res.token) {
    localStorage.setItem('token', res.token);
  }
  if (res.isAdmin !== undefined) {
    localStorage.setItem('isAdmin', res.isAdmin.toString());
  }
  if (res.username) {
    localStorage.setItem('username', res.username);
  }

     console.log('API response:', res);
      console.log('Login uspješan',res);
    this.router.navigate(['/employees']);
    },
    error: err => console.error('Login error', err) 
  });
}

}