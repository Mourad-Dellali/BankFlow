using BankFlow.Domain.Entities;

namespace BankFlow.Application.Abstractions;

public interface IPasswordHasherService
{
    string HashPassword(User user, string password);
    bool Verify(User user, string password);
}
