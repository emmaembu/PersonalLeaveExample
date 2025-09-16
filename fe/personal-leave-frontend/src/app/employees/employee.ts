import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams, HttpHeaders,HttpInterceptor, HttpRequest, HttpEvent, HttpHandler } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import { Employee } from './employee.model';
import { Router } from '@angular/router';
import { ENV } from '../env.token';

export interface EmployeeResponse
{
  data : Employee[],
  totalCount: number
}

@Injectable({ providedIn: 'root' })

export class EmployeeService {
  //private http = inject(HttpClient);
  constructor(private http: HttpClient) { }
  private apiUrl = `${environment.apiUrl}/Employee`;

  getEmployees(
    page: number,
    pageSize: number,
    searchTerm : string ='',
    sort: string = '',
    sortDirection: string = '',
  ): Observable<EmployeeResponse>
  {
const params = new HttpParams()
  .set('page', page.toString())
  .set('pageSize', pageSize.toString())
  .set('search', searchTerm)
  .set('sortAsc', sortDirection === 'asc' ? 'true' : 'false')
  .set('sortBy', sort);


    return this.http.get<EmployeeResponse>(this.apiUrl, {params});
  }

  getById(id: number): Observable<any> {
    return this.http.get(`${this.apiUrl}/${id}`);
  }

  create(data: any): Observable<any> {
    const token = localStorage.getItem('jwt');
    const headers = new HttpHeaders().set('Authorization', 'Bearer ${token}');
    return this.http.post(this.apiUrl, data,{headers});
  }

  update(id: number, data: any): Observable<any> {
    return this.http.put(`${this.apiUrl}/${id}`, data);
  }

  delete(id:number): Observable<void>{ 
   //const token = localStorage.getItem('token');
   //const headers = new HttpHeaders().set('Authorization', 'Bearer ${token}');
    return this.http.delete<void>(`${this.apiUrl}/${id}`)}
}



