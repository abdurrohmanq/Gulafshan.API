using ErrorOr;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Queries.GetCustomers;

public sealed record GetCustomersQuery : FilteringRequest, IRequest<ErrorOr<PagedList<CustomerModel>>>;
