import { Component, signal, effect,inject,OnInit } from '@angular/core';
import {NgIf, NgFor, AsyncPipe} from '@angular/common';
import { FormsModule } from '@angular/forms';
import { EmployeeResponse, EmployeeService } from '../employee';
import { Employee } from '../employee.model';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { HttpClient,  withFetch } from '@angular/common/http';
import { Routes} from '@angular/router';
import { Router } from '@angular/router';
import {write, utils, WorkBook, WorkSheet} from 'xlsx';
import {saveAs} from 'file-saver';


@Component({
  selector: 'app-employees',
  standalone:true,
  imports: [FormsModule, CommonModule,RouterModule],
  providers :[EmployeeService],
  templateUrl: './list.html',
})



export class ListComponent implements OnInit {
  private service = inject(EmployeeService);
    isAdmin: boolean = false;
ngOnInit():void {
   this.isAdmin = localStorage.getItem("isAdmin")==='true';
  this.loadEmployees()
  
}

  employees : Employee[]= [];
  totalCount = 0;
  page = 1;
  pageSize = 10;
  searchTerm = '';
  sort='name';
  sortDirection='asc';


  
  loadEmployees(){
    this.service.getEmployees(this.page, this.pageSize, this.searchTerm, this.sort, this.sortDirection)
    .subscribe(res=>{
      this.employees = res.data;
      this.totalCount = res.data.length;
       console.log('Dobiveni podaci', res);
    })
  }

        onDelete(id : number): void { 
      if(confirm("Jeste li sigurna da želite ukloniti ovog zaposlenika? ")){
          this.service.delete(id).subscribe(() => {
            this.employees = this.employees.filter(e => e.id !== id);
          });
      }
    }
  onSearch(){
    this.page = 1;
    this.loadEmployees();
  }

  changeSort(field: string){
    this.sort = field;
    this.loadEmployees();
  }

  nextPage(){
if (this.page * this.pageSize < this.totalCount) {
  this.page++;
  this.loadEmployees();
}
  }
  prevPage()
  {
    if(this.page > 1)
    {
      this.page--;
      this.loadEmployees();
    }
  }

    constructor(private router:Router) {}

    editEmployee(id: number){
      this.router.navigate(['/employees/edit',id])

    }

      addEmployee(){
      this.router.navigate(['/employees/add'])

    }

    exportToExcel() : void {

      const exportData = this.employees.map(e=>({
        Ime : e.name,
        Prezime : e.surname,
        Odjel : e.department,
        RadnoMjesto : e.position,
        Staz : e.workYears,
        GO : e.annualLeaveDays
      }));
      const worksheet : WorkSheet = utils.json_to_sheet(exportData);

      const workbook : WorkBook = { Sheets : { 'Employees': worksheet}, SheetNames : ['Employees']};

      const excelBuffer : any = write(workbook, {bookType: 'xlsx', type:'array'});
      const currentDate = new Date();
      const fileName = `Zaposlenici_${currentDate.getFullYear()}-${currentDate.getMonth()+1}-${currentDate.getDate()}.xlsx`
      this.saveAsExcelFile(excelBuffer, fileName);
    }

    private saveAsExcelFile(buffer:any, fileName : string) : void {
      const data : Blob = new Blob([buffer], {
        type: 'application/octet-stream'
      });
      
      saveAs(data,fileName);
    }


}


