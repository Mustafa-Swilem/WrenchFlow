using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using WrenchFlow.BLL.Services.Implementations;
using WrenchFlow.BLL.Services.Interfaces;
using WrenchFlow.DAL.Entities;

namespace WrenchFlow.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessServices(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IVehicleService, VehicleService>();
        services.AddScoped<ISpecializationService, SpecializationService>();

        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ISparePartService, SparePartService>();
        services.AddScoped<IJobOrderService, JobOrderService>();
        services.AddScoped<IFaultService, FaultService>();
        services.AddScoped<IFaultPartService, FaultPartService>();
        services.AddScoped<IInvoiceService, InvoiceService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IReleaseService, ReleaseService>();
        services.AddScoped<IActivityLogService, ActivityLogService>();
        services.AddScoped<IAssignmentService, AssignmentService>();

        return services;
    }
}