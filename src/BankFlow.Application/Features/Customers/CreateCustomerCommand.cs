using BankFlow.Application.Contracts.Customers;
using MediatR;

namespace BankFlow.Application.Features.Customers;

public sealed record CreateCustomerCommand(string FullName, string NationalId) : IRequest<CustomerResponse>;
