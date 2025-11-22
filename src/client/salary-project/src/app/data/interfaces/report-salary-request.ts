export interface ReportSalaryRequest {
  firstName: string,
  lastName: string,
  dateOfBirth: string;
  employeeNumber: string;
  job_function: string;
  experience: number;
  region: string;
  minSalary: number | null;
  maxSalary: number | null;
}
