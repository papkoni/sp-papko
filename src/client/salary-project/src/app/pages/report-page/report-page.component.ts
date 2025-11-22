import { Component, inject, OnInit} from '@angular/core';
import {ActivatedRoute} from '@angular/router';
import {EmployeeReportComponent} from '../../common-ui/report/employee-report.component';
import {ReportSalaryRequest} from '../../data/interfaces/report-salary-request';
import {PdfExportButtonComponent} from '../../common-ui/pdf-export-button/pdf-export-button.component';

@Component({
  selector: 'app-report-page',
  imports: [
    EmployeeReportComponent,
    PdfExportButtonComponent
  ],
  templateUrl: './report-page.component.html',
  styleUrl: './report-page.component.scss'
})
export class ReportPageComponent implements OnInit{
  activatedRoute = inject(ActivatedRoute);
  reportSalaryRequest: ReportSalaryRequest | null = null;
  ngOnInit() {
    this.activatedRoute.queryParams.subscribe(params => {
      if (params['report']) {
        this.reportSalaryRequest = JSON.parse(params['report']);
      }
    });
  }
}
