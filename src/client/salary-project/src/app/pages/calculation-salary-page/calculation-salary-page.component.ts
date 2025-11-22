import {Component, inject, OnInit} from '@angular/core';
import {FormBuilder, ReactiveFormsModule, Validators} from '@angular/forms';
import {SalaryService} from '../../data/services/salary.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import {CalculationSalaryRequest} from '../../data/interfaces/calculation-salary-request';
import {ReportSalaryRequest} from '../../data/interfaces/report-salary-request';
import {Router} from '@angular/router';

@Component({
  selector: 'app-calculation-salary-page',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatNativeDateModule
  ],
  templateUrl: './calculation-salary-page.component.html',
  styleUrl: './calculation-salary-page.component.scss'
})
export class CalculationSalaryPageComponent implements OnInit {
  fb = inject(FormBuilder);
  salaryService = inject(SalaryService);
  maxDate = new Date();
  router = inject(Router);

  ngOnInit(): void {
  }

  salaryForm = this.fb.group({
    firstName: this.fb.control<string>('', { validators: Validators.required }),
    lastName: this.fb.control<string>('', { validators: Validators.required }),
    dateOfBirth: this.fb.control<string>('', { validators: Validators.required }),
    employeeNumber: this.fb.control<string>('', { validators: Validators.required }),
    job_function: this.fb.control<string>('Developer', { validators: Validators.required }),
    experience: this.fb.control<number>(0, { validators: [Validators.required, Validators.min(0)] }),
    region: this.fb.control<string>('Boston', { validators: Validators.required }),
    minSalary: this.fb.control<number | null>(0),
    maxSalary: this.fb.control<number | null>(0),
  });


  onCalculateSalary(): void {
    const { job_function, region, experience } = this.salaryForm.getRawValue();

    const requestData: CalculationSalaryRequest = {
      job_function: job_function!,
      experience: Number(experience),
      region: region!,
    };


    this.salaryService.calculateSalary(requestData)
      .subscribe(salaryRange => {
        console.log(salaryRange);


        this.salaryForm.patchValue({
          minSalary: salaryRange.minSalary,
          maxSalary: salaryRange.maxSalary
        });
        console.log(this.salaryForm.value.minSalary);
      });
  }

  onGenerateReport(): void {
    if (this.salaryForm.valid) {
      const formValue = this.salaryForm.getRawValue();
      const reportSalaryRequest: ReportSalaryRequest = {
        firstName: formValue.firstName!,
        lastName: formValue.lastName!,
        dateOfBirth: formValue.dateOfBirth!,
        employeeNumber: formValue.employeeNumber!,
        job_function: formValue.job_function!,
        experience: formValue.experience!,
        region: formValue.region!,
        minSalary: formValue.minSalary !== null ? formValue.minSalary : null,
        maxSalary: formValue.maxSalary !== null ? formValue.maxSalary : null,
      };
      this.router.navigate(['report'], { queryParams: { report: JSON.stringify(reportSalaryRequest) } });
    }
  }
}


