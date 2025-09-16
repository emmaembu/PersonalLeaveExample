This is a demo application showcasing employee management with full-stack features using Angular 20 (frontend) and .NET (backend). Designed as a technical demo, it demonstrates authentication, authorization, CRUD operations, and data export.


## Table of Contents
- [Features]
- [Tech Stack]
- [Installation]
- [Usage]
- [API Overview]
- [Notes]


## Features

- **Login & JWT Authentication:** Secure login using hashed passwords seeded initially in the database. Tokens include claims and admin information.
- **User Roles & Authorization:** Different user roles determine access. Admins can create and delete employees; regular users have limited access.
- **CRUD Operations:** Create, Read, Update, Delete employees with reactive forms.
- **Excel Export:** Export employee list to Excel with current data.
- **Pagination & Filtering:** Efficient navigation and search in employee list.
- **Form Validation:** Validators ensure data integrity (e.g., minimum length, required fields).
- **Toast Notifications:** Feedback messages on successful or failed operations.
- **Backend Versioning:** API versioning implemented to handle future updates and backward compatibility.
- **Global Exception Handling:** Standardized error responses from backend API.
- **Performance Optimization:** Angular OnPush Change Detection strategy applied to reduce unnecessary re-renders.

## Tech Stack

- **Frontend:** Angular 20, TypeScript, RxJS
- **Backend:** .NET 8, C#, ASP.NET Core Web API
- **Database:** SQL Server 
- **Authentication:** JWT tokens
- **Excel Export:** `xlsx` library
- **Notifications:** Toast messages
- **Version Control:** Git/GitHub

## Installation

### Frontend
```bash
cd .fe
npm install
ng serve

Backend

cd .be
dotnet restore
dotnet run

Usage

1. Open the Angular frontend in your browser: http://localhost:4200.
2. Log in using seeded credentials.
3. Access Employee list:
Admins: Can create and delete employees
Regular users: Can view employee list, update their  info and export to Excel.
4. Use filters, pagination, and sorting in employee list.

API Overview

Endpoint Method Auth Description

/api/v1/login POST No Authenticate user and return JWT
/api/v1/employees GET Yes Get paginated, filtered employee list
/api/v1/employees POST Admin Only Create a new employee
/api/v1/employees/{id} PUT Admin Only Update employee details
/api/v1/employees/{id} DELETE Admin Only Delete an employee


JWT tokens include claims such as IsAdminTrue to enforce role-based access.

Notes

Initial users are seeded in the database with hashed passwords.
JWT tokens include claims like IsAdminTrue to enforce role-based policies.
Admin-only actions (Create/Delete) are protected both at frontend (button disabled) and backend (Authorize policy).
Reactive forms handle all employee input and validation.
Excel export and frontend features are compatible with Angular 20.
All backend operations return structured JSON responses for easier frontend handling.

This is a demo project for learning purpose.
