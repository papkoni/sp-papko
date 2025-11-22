using HandlebarsDotNet;
using PuppeteerSharp;
using PuppeteerSharp.Media;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.Salary;

namespace SalaryProlect.Application.Services;

public class ReportService: IReportService
{
    public async Task<byte[]> GenerateReport(
        SalaryCalculationReportRequestDto  reportRequestDto,
        CancellationToken cancellationToken = default)
    {
        var templatePath = Path.Combine(
            AppContext.BaseDirectory,
            "Infrastructure",
            "Reports",
            "Templates",
            "salary-report.hbs");
        var templateContent = await File.ReadAllTextAsync(templatePath,  cancellationToken);
        var template = Handlebars.Compile(templateContent);
        
        var html = template(reportRequestDto);

        var browserFetcher = new BrowserFetcher();
        await browserFetcher.DownloadAsync();

        await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true
        });

        await using var page = await browser.NewPageAsync();
        await page.SetContentAsync(html);
        await page.EvaluateExpressionHandleAsync("document.fonts.ready");

        var pdfData = await page.PdfDataAsync(new PdfOptions
        {
            Format = PaperFormat.A4,
            PrintBackground = true,
            MarginOptions = new MarginOptions
            {
                Top = "50px",
                Right = "20px",
                Bottom = "50px",
                Left = "20px"
            }
        });

        return pdfData;
    }
}