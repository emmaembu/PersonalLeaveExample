import { Component, OnInit } from '@angular/core';
import { FormBuilder,FormGroup,Validators,AbstractControl, ValidationErrors,ReactiveFormsModule } from '@angular/forms';
import { EmployeeService } from '../employee';
import { ActivatedRoute, Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ENV } from '../../env.token';
import { ToastrService } from 'ngx-toastr';


@Component({
  selector: 'app-employee-form',
  standalone: true,
  imports: [CommonModule,ReactiveFormsModule],
  templateUrl: './employee-form.html'
})
export class EmployeeFormComponent implements OnInit {
  employeeForm! : FormGroup;
  employeeId? : number;
  isEdit : boolean = false;
  isAdmin: boolean = false;

  constructor(
    private fb: FormBuilder,
    private employeeService: EmployeeService,
    private route: ActivatedRoute,
    private router: Router,
    private toastr : ToastrService
  ){}

  ngOnInit(): void {
    this.isAdmin;
    this.employeeForm = this.fb.group(
      {
        name :['',[Validators.required,Validators.minLength(3)]],
        surname :['',[Validators.required,Validators.minLength(3)]],
        department :['',Validators.required],
        position :['',Validators.required],
        hireTime :['',Validators.required],//popravi da ne može biti u budućnost,
      }
    );

    this.route.params.subscribe(
      params => {
        if (params['id']){
          this.employeeId =+params['id'];
          this.isEdit = true;

          this.employeeService.getById(this.employeeId).subscribe(
            emp => {this.employeeForm.patchValue(emp);}
          );
        }
      }
    );
  }
  onSubmit() {
    if(this.employeeForm.invalid){console.log('Forma ne valja'); return;} 

    console.log('Forma valja');

if (this.isEdit ?? this.employeeId) {
  this.employeeService.update(this.employeeId!, this.employeeForm.value).subscribe(() => {
    this.toastr.success('Uspješno ažurirano!', 'Uspjeh');
    this.router.navigate(['/employees']);
  });
}
else {
  this.employeeService.create(this.employeeForm.value).subscribe(() => {
    this.toastr.success('Uspješno kreirano!', 'Uspjeh');
    this.router.navigate(['/employees']);
  });
}
  }

      onDelete(id : number){ 
      if(confirm("Jeste li sigurna da želite ukloniti ovog zaposlenika? ")){
          this.employeeService.delete(id).subscribe({
            next : () => {
              this.toastr.success("Zaposlenik uspješno izbrisan.");
              this.router.navigate(['/employees']);
            }, error : () => {
              this.toastr.success("Greška pri brisanju.");
            }
          });
      }
    }
}
