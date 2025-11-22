import {Component, inject, Input} from '@angular/core';
import {ReportSalaryRequest} from '../../data/interfaces/report-salary-request';
import {PdfExportService} from '../../data/services/pdf-export.service';

@Component({
  selector: 'app-pdf-export-button',
  templateUrl: './pdf-export-button.component.html',
  styleUrls: ['./pdf-export-button.component.scss']
})
export class PdfExportButtonComponent {
  @Input({ required: true }) targetElement!: HTMLElement;

  @Input({ required: true }) reportData!: ReportSalaryRequest;

  private readonly pdfExportService = inject(PdfExportService);

  public isLoading = false;

  public async generatePDF(): Promise<void> {
    if (!this.targetElement || !this.reportData) {
      console.error("Target element or report data is not provided to the component!");
      return;
    }

    this.isLoading = true;
    const fileName = `Отчет_по_сотруднику_${this.reportData.lastName}`;

    try {
      await this.pdfExportService.exportElementAsPdf(this.targetElement, fileName);
    } finally {
      this.isLoading = false;
    }
  }
}

