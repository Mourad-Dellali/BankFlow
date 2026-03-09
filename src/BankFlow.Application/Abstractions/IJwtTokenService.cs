using BankFlow.Domain.Entities;

namespace BankFlow.Application.Abstractions;

public interface IJwtTokenService
{
    string CreateToken(User user);
}
