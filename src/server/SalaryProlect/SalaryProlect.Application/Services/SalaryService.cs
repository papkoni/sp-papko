using SalaryProlect.Application.Abstractions.Services;
using SalaryProlect.Application.DTOs.Salary;
using SalaryProlect.Persistence.Abstractions;

namespace SalaryProlect.Application.Services;

public class SalaryService(
    IUnitOfWork unitOfWork): ISalaryService
{
    private const decimal  ExperienceFactor = 5.1m;
    private const int SalaryStepDivisor = 20;
    private const decimal  LeadBonusPercentage = 0.1m;
    
    public async Task<SalaryCalculationResponseDto> CalculateSalaryRange(
        SalaryCalculationRequestDto requestDto,
        CancellationToken cancellationToken)
    {
        var salaryCriteria = await unitOfWork.SalaryCriteriaRepository.
            GetByFunctionAndRegionAsync(
                requestDto.Function,
                requestDto.Region,
                cancellationToken) 
                             ?? throw new InvalidOperationException(
            $"No salary criteria found for " +
            $"{requestDto.Function} in {requestDto.Region}");


        var bonus = CalculateLeadBonusCoefficient(
            salaryCriteria.IsLead,
            salaryCriteria.MaxSalary);
        
        var salaryCoefficient = CalculateSalaryCoefficient(
            salaryCriteria.MaxSalary,
            salaryCriteria.MinSalary,
            bonus) ;
        
        var calculatedMinSalary = CalculateMinSalary(
            salaryCriteria.MinSalary,
            requestDto.Experience,
            salaryCoefficient);
        
        var calculatedMaxSalary = CalculateMaxSalary(
            salaryCoefficient, 
            requestDto.Experience,
            salaryCriteria.MinSalary,
            bonus);
        
        return new SalaryCalculationResponseDto(
            calculatedMinSalary, 
            calculatedMaxSalary);
    }
    
    private decimal  CalculateMinSalary(
        decimal  minSalary,
        int experience,
        decimal  salaryCoefficient)
    {
       var value  = minSalary + (Convert.ToDecimal(experience) / ExperienceFactor) * salaryCoefficient;
       return Math.Ceiling(value / 100) * 100;
    }

    private decimal  CalculateMaxSalary(
        decimal  salaryCoefficient,
        int experience,
        decimal  minSalary,
        decimal  bonus)
    {
        return salaryCoefficient * experience + minSalary + bonus;
    }

    private decimal  CalculateSalaryCoefficient(
        decimal  maxSalary,
        decimal  minSalary,
        decimal  bonus)
    {
        return ((maxSalary - minSalary - bonus) / SalaryStepDivisor);
    }

    private decimal  CalculateLeadBonusCoefficient(
        bool isLead,
        decimal  maxSalary)
    {
        return isLead ? maxSalary * LeadBonusPercentage : 0.0m;
    }
}