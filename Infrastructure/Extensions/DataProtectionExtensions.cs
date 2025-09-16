using Infrastructure.Data;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

//public static class DataProtectionExtensions
//{
//    public static IServiceCollection AddCustomDataProtection(
//        this IServiceCollection services,
//        IConfiguration config)
//    {
//        services.AddDataProtection()
//            .PersistKeysToDbContext<ApplicationDbContext>()
//            .SetApplicationName("Gefine")
//            .SetDefaultKeyLifetime(TimeSpan.FromDays(90));

//        return services;
//    }
//}