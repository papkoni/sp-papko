import {inject, Injectable} from '@angular/core';
import {HttpClient} from '@angular/common/http';
import {CalculationSalaryRequest} from '../interfaces/calculation-salary-request';
import {SalaryRange} from '../interfaces/salary-range';
import {ReportSalaryRequest} from '../interfaces/report-salary-request';

@Injectable({
  providedIn: 'root'
})
export class SalaryService {
  http = inject(HttpClient)

  baseUrl: string = 'http://localhost:5178/api/';

  calculateSalary(payload: CalculationSalaryRequest){
    return this.http.post<SalaryRange>(
      `${this.baseUrl}salary`,
      payload)
  }

  downloadSalaryReport(payload: ReportSalaryRequest) {
    return this.http.post(
      `${this.baseUrl}salary/report`,
      payload,
      {
        responseType: 'blob',
        observe: 'response'
      }
    )
  }
}
