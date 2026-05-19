using System;
using ClearBank.DeveloperTest.Data;
using ClearBank.DeveloperTest.Services;
using ClearBank.DeveloperTest.Types;
using ClearBank.DeveloperTest.Validation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace ClearBank.DeveloperTest.Extensions
{
    public static class PaymentServiceCollectionExtensions
    {
        //to be included in the project service config file
        public static IServiceCollection AddPaymentServices(this IServiceCollection services, IConfiguration configuration)
        {
            if (services == null) throw new ArgumentNullException("services");
            if (configuration == null) throw new ArgumentNullException("configuration");

            services
                .AddOptions<PaymentOptions>()
                .Bind(configuration.GetSection(PaymentOptions.SectionName))
                .ValidateOnStart();

            services.AddSingleton<AccountDataStore>();
            services.AddSingleton<BackupAccountDataStore>();
            services.AddSingleton<IAccountStoreProvider, AccountStoreProvider>();
            services.AddSingleton<IPaymentValidator, BacsPaymentValidator>();
            services.AddSingleton<IPaymentValidator, FasterPaymentsPaymentValidator>();
            services.AddSingleton<IPaymentValidator, ChapsPaymentValidator>();
            services.AddSingleton<IPaymentValidatorFactory, PaymentValidatorFactory>();
            services.AddSingleton<IPaymentService, PaymentService>();

            return services;
        }
    }
}
