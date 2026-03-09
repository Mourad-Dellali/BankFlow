using BankFlow.Application.Abstractions;
using BankFlow.Application.Contracts.Customers;
using BankFlow.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace BankFlow.Application.Features.Customers;

public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, CustomerResponse>
{
    private readonly IBankFlowDbContext _dbContext;

    public CreateCustomerCommandHandler(IBankFlowDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CustomerResponse> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var exists = await _dbContext.Customers
            .AnyAsync(c => c.NationalId == request.NationalId, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException("A customer with this national ID already exists.");
        }

        var customer = new Customer
        {
            FullName = request.FullName.Trim(),
            NationalId = request.NationalId.Trim()
        };

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return new CustomerResponse(customer.Id, customer.FullName, customer.NationalId, customer.CreatedUtc);
    }
}
