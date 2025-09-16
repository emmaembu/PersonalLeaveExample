import { Injectable } from "@angular/core";

@Injectable({providedIn : 'root'})

export class AuthService {getToken() :string {
    return localStorage.getItem('token') || '';
}

isAsdmin(): boolean{ return localStorage.getItem('isAdmin')=== 'true'}}