import { Injectable } from '@angular/core';
import html2canvas from 'html2canvas';
import jsPDF from 'jspdf';


const PDF_OPTIONS = {
  A4_WIDTH_MM: 210,
  A4_HEIGHT_MM: 297,
  MARGIN_MM: 10,
  CANVAS_SCALE: 2,
};

@Injectable({
  providedIn: 'root'
})
export class PdfExportService {
  public async exportElementAsPdf(
    elementToExport: HTMLElement,
    fileName: string
  ): Promise<void> {
    if (!elementToExport) {
      console.error('Element for PDF export is not provided!');
      return;
    }

    try {
      const canvas = await html2canvas(elementToExport, {
        scale: PDF_OPTIONS.CANVAS_SCALE,
        useCORS: true,
      });

      const imageData = canvas.toDataURL('image/png');
      const canvasWidth = canvas.width;
      const canvasHeight = canvas.height;

      const pageWidth = PDF_OPTIONS.A4_WIDTH_MM;
      const pageHeight = PDF_OPTIONS.A4_HEIGHT_MM;
      const pageMargin = PDF_OPTIONS.MARGIN_MM;

      const contentWidth = pageWidth - pageMargin * 2;
      const contentHeight = pageHeight - pageMargin * 2;

      const canvasAspectRatio = canvasWidth / canvasHeight;
      const imgWidth = contentWidth;
      const imgHeight = imgWidth / canvasAspectRatio;

      const doc = new jsPDF('p', 'mm', 'a4');

      let heightLeft = imgHeight;
      let position = 0;

      doc.addImage(imageData, 'PNG', pageMargin, pageMargin, imgWidth, imgHeight);
      heightLeft -= contentHeight;

      while (heightLeft > 0) {
        position -= pageHeight;
        doc.addPage();
        doc.addImage(imageData, 'PNG', pageMargin, position, imgWidth, imgHeight);
        heightLeft -= contentHeight;
      }

      doc.save(`${fileName}.pdf`);

    } catch (error) {
      console.error('Error during PDF generation:', error);
    }
  }
}
