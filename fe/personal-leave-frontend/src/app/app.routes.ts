import { Route } from '@angular/router';

import { LoginComponent } from './login'; 
import { ListComponent } from './employees/list/list'; 
import { EmployeeFormComponent } from './employees/employee-form/employee-form';

export const ROUTES: Route[] = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'employees', component: ListComponent},
  { path: 'employees/add', component: EmployeeFormComponent},
  { path: 'employees/edit/:id', component: EmployeeFormComponent},
  { path: '', redirectTo: 'employees', pathMatch: 'full' },
];