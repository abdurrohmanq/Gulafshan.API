using ErrorOr;
using Gulafshan.Application.Common.Models;
using Gulafshan.Application.Features.Customers.Common;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery(
    string? Search,
    int PageNumber = 1,
    int PageSize = 20) : IRequest<ErrorOr<PagedResult<CustomerResponse>>>;
