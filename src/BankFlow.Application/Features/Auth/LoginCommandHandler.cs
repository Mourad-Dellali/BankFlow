using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Auth;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.Auth;

public sealed class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse?>
{
    private readonly IBankFlowDbContext _dbContext;
    private readonly IPasswordHasherService _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(
        IBankFlowDbContext dbContext,
        IPasswordHasherService passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _dbContext = dbContext;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<LoginResponse?> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _dbContext.Users
            .SingleOrDefaultAsync(u => u.Username == request.Username && u.IsActive, cancellationToken);

        if (user is null)
        {
            return null;
        }

        if (!_passwordHasher.Verify(user, request.Password))
        {
            return null;
        }

        var token = _jwtTokenService.CreateToken(user);
        return new LoginResponse(token, DateTime.UtcNow.AddMinutes(30), user.Username, user.Role.ToString());
    }
}
