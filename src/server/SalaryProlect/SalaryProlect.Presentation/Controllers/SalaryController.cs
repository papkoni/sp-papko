using Microsoft.AspNetCore.Mvc;
using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.Salary;
using SalaryProlect.Application.Infrastructure.Authentication;
using SalaryProlect.Persistence.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace SalaryProlect.Presentation.Controllers;


[ApiController]
[Route("api/salary")]
[SwaggerTag("Endpoints for calculating salaries.")]
public class SalaryController(
    ISalaryService salaryService,
    IReportService reportService) : ControllerBase
{
    [HttpPost]
    [HasPermission(Permission.SalaryCalculate)]
    [SwaggerOperation(
        Summary = "Calculate a salary range",
        Description = "Calculates the minimum and maximum salary range based on a candidate's function, region, and years of experience.")]
    [SwaggerResponse(200, "Successfully calculated the salary range.", typeof(SalaryCalculationResponseDto))]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred, possibly due to missing salary criteria.")]
    public async Task<IActionResult> CalculateSalary(
        [FromBody] SalaryCalculationRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await salaryService.CalculateSalaryRange(request, cancellationToken);
        return Ok(result);
    }
    
    [HttpPost("report")] 
    [HasPermission(Permission.SalaryCalculate)]
    [SwaggerOperation(
        Summary = "Generate a salary PDF report",
        Description = "Generates and returns a salary calculation report as a PDF file.")]
    [SwaggerResponse(200, "Successfully generated and returned the PDF report.", typeof(FileContentResult))]
    [SwaggerResponse(401, "Authentication failed (handles `UnauthorizedException`, `InvalidTokenException`).")]
    [SwaggerResponse(403, "Access is forbidden for the authenticated user (handles `ForbiddenException`).")]
    [SwaggerResponse(500, "An unexpected internal server error occurred during PDF generation.")]
    public async Task<IActionResult> GenerateSalaryReport(
       [FromBody] SalaryCalculationReportRequestDto request,
       CancellationToken cancellationToken)
    {
        var pdfData = await reportService.GenerateReport(request, cancellationToken);

        return File(
            pdfData, 
            "application/pdf",
            $"report-{request.EmployeeNumber}.pdf");
    }
}