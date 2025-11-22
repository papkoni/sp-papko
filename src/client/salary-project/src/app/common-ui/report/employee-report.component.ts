import { Component, Input, ElementRef, inject } from '@angular/core';
import {ReportSalaryRequest} from '../../data/interfaces/report-salary-request';

@Component({
  selector: 'app-employee-report',
  templateUrl: './employee-report.component.html',
  styleUrls: ['./employee-report.component.scss']
})
export class EmployeeReportComponent {
  @Input() reportData!: ReportSalaryRequest;
  public elementRef = inject(ElementRef);

  reportFields: ReportField[]  = [
    { key: 'lastName', label: 'Last Name' },
    { key: 'firstName', label: 'First Name' },
    { key: 'dateOfBirth', label: 'Birth Date' },
    { key: 'employeeNumber', label: 'Employee Number' },
    { key: 'job_function', label: 'Function' },
    { key: 'experience', label: 'Experience' },
    { key: 'region', label: 'Region' },
    { key: 'salary', label: 'Salary' }
  ];
}
type ReportField = {
  key: keyof ReportSalaryRequest | 'salary';
  label: string;
};

