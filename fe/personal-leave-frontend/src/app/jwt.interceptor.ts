import { inject, Injectable } from "@angular/core";
import { HttpEvent, HttpHandler, HttpInterceptor, HttpRequest, HttpInterceptorFn } from "@angular/common/http";
import { Observable } from "rxjs";

export const tokenInterceptor : HttpInterceptorFn = (req, next) =>
{
    const token = localStorage.getItem('token');
    const cloned = token ? req.clone({headers : req.headers.set('Authorization', `Bearer ${token}`)}) : req;
    return next(cloned);
}