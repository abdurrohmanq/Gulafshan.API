using ErrorOr;
using Gulafshan.Application.Features.Payments.Queries.Models;
using Gulafshan.Paging;
using MediatR;

namespace Gulafshan.Application.Features.Payments.Queries.GetAllPayments;

/// <summary>
/// Barcha to'lovlar (admin paneli) — holat (`Status equals`) va tranzaksiya ID
/// (`ExternalTransactionId contains`) generik filter orqali. Faqat admin.
/// </summary>
public sealed record GetAllPaymentsQuery : FilteringRequest, IRequest<ErrorOr<PagedList<AdminPaymentModel>>>;
