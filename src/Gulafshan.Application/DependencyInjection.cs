using FluentValidation;
using Gulafshan.Application.Behaviors;
using Gulafshan.Application.Common.Interfaces;
using Gulafshan.Application.Common.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Gulafshan.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<ICustomerContext, CustomerContext>();
        services.AddScoped<IPaymentConfirmationService, PaymentConfirmationService>();
        services.AddScoped<IPaymentRefundService, PaymentRefundService>();
        services.AddScoped<ICategoryAttributeResolver, CategoryAttributeResolver>();
        services.AddScoped<IProductAttributeValidator, ProductAttributeValidator>();
        services.AddScoped<IProductRatingRecalculator, ProductRatingRecalculator>();

        return services;
    }
}
