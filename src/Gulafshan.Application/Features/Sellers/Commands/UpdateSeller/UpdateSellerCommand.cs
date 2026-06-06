using ErrorOr;
using Gulafshan.Application.Features.Sellers.Common;
using Gulafshan.Domain.Enums;
using MediatR;

namespace Gulafshan.Application.Features.Sellers.Commands.UpdateSeller;

public sealed record UpdateSellerCommand(
    Guid Id,
    string FirstName,
    string LastName,
    string? MiddleName,
    DateOnly? DateOfBirth,
    Gender? Gender,
    string Phone,
    string? SecondaryPhone,
    string? TelegramUsername,
    string? PassportSeries,
    string? PassportNumber,
    string? Pinfl,
    string? BankName,
    string? BankCardNumber,
    string? BankCardHolderName) : IRequest<ErrorOr<SellerResponse>>;
