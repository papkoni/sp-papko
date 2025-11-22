namespace SalaryProlect.Application.Abstractions.Security;

public interface IPasswordHasher
{
    string Generate(string password);
    bool Verify(string password, string hashPassword);

}