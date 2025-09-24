using Microsoft.EntityFrameworkCore;
using Orders.Backend.Data;
using Orders.Backend.Infrastructure.Implementations;
using Orders.Backend.Infrastructure.Interfaces;
using Orders.Backend.Repositories.Implementations;
using Orders.Backend.Repositories.Interfaces;
using Orders.Backend.UnitsOfWork.Implementations;
using Orders.Backend.UnitsOfWork.Interfaces;

namespace Orders.Backend.DependencyInjection;

public static class Dependence
{
    public static IServiceCollection InjectDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        // Registrar DbContext
        services.AddDbContext<DataContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DockerConnection")));

        // HttpClientFactory
        services.AddHttpClient();
        services.AddTransient<SeedDb>();

        services.AddScoped(typeof(IGenericUnitOfWork<>), typeof(GenericUnitOfWork<>));
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        services.AddScoped<ICountriesUnitOfWork, CountriesUnitOfWork>();
        services.AddScoped<ICountriesRepository, CountriesRepository>();

        services.AddScoped<ICategoryRepository, CategoryRepository>();


        // Inyectar el logger en el sistema de dependencias
        //services.AddSingleton<ILoggerManager, FileLogger>();
        // Inyectamos SerilogLogger como singleton
        //services.AddSingleton<ILoggerManager, SerilogLogger>();

        ////services.AddScoped<IMailHelper, MailHelper>();
        ////services.AddScoped<IsmtpClient, SmtpClientWrapper>();

        //services.AddScoped<IIEmailUnitOfWork, IEmailUnitOfWork>();
        //services.AddScoped<IEmailService, EmailService>();

        //services.AddScoped<ITranslationUnitOfWork, TranslationUnitOfWork>();
        //services.AddScoped<ITranslationService, TranslationService>();

        //services.AddScoped<IBlacklistEmailDomainUnitOfWork, BlacklistEmailDomainUnitOfWork>();
        //services.AddScoped<IBlacklistEmailDomainRepository, BlacklistEmailDomainRepository>();

        //services.AddScoped<ITokenUnitOfWork, TokenUnitOfWork>();
        //services.AddScoped<ITokenService, TokenService>();

        //services.AddScoped<ICountryCodeUnitOfWork, CountryCodeUnitOfWork>();
        //services.AddScoped<ICountryCodeRepository, CountryCodeRepository>();

        //services.AddScoped<Iexternal_PartnerUnitOfWork, External_PartnerUnitOfwork>();
        //services.AddScoped<Iexternal_PartnerRepository, external_PartnerRepository>();

        //services.AddScoped<IUsersUnitOfWork, UsersUnitOfWork>();
        //services.AddScoped<IUsersRepository, UsersRepository>();
        return services;
    }
}
