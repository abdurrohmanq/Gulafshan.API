using ErrorOr;
using Gulafshan.Application.Features.Customers.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Customers.Queries.GetAllCustomers;

/// <summary>
/// Barcha xaridorlar (admin paneli) — ism (`FirstName contains`) generik filter orqali.
/// Faqat admin.
/// </summary>
public sealed record GetAllCustomersQuery : FilteringRequest, IRequest<ErrorOr<PagedList<AdminCustomerModel>>>;
