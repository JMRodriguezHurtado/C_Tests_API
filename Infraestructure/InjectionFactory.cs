using GSUPAXRADARCatalogs.Application.DTO;
using GSUPAXRADARCatalogs.Application.Services;
using GSUPAXRADARCatalogs.Core.Entities;
using GSUPAXRADARCatalogs.Core.Interfaces;
using GSUPAXRADARCatalogs.Core.Services;
using GSUPAXRADARCatalogs.Infraestructure.Data;
using GSUPAXRADARCatalogs.Infraestructure.Services;

namespace GSUPAXRADARCatalogs.Infraestructure
{
    /// <summary>
    /// InjectionFactory Class
    /// </summary>
    public static class InjectionFactory
    {
        /// <summary>
        /// Registro de inyección de dependencias
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        /// <exception cref="ArgumentException"></exception>
        public static void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            try
            {
                #region Fabrica de conexiones
                var connectionStringEncrypt = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
                var appSettingsSecurityKeys = configuration.GetSection("SecurityKeys");
                services.Configure<SecurityKeys>(appSettingsSecurityKeys);
                var securityKeys = appSettingsSecurityKeys.Get<SecurityKeys>();

                var connectionString = Encryption.Decodificar(connectionStringEncrypt);
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new ArgumentException("La cadena de conexión no puede ser nula o vacía.", nameof(connectionString));
                }

                services.AddSingleton<IDbConnectionFactory>(new DbConnectionFactory(connectionString));
                services.AddTransient<ValidateCatalogService>();
                services.AddScoped<IQueryCatalogRepository>(provider => new QueryCatalogRepository(provider.GetRequiredService<IDbConnectionFactory>()));
                services.AddScoped<ICreateCatalogRepository>(provider => new CreateCatalogRepository(provider.GetRequiredService<IDbConnectionFactory>(), provider.GetRequiredService<ValidateCatalogService>(), provider.GetRequiredService<ILogger<CreateCatalogRepository>>()));
                services.AddScoped<IUpdateCatalogRepository>(provider => new UpdateCatalogRepository(provider.GetRequiredService<IDbConnectionFactory>(), provider.GetRequiredService<ValidateCatalogService>(), provider.GetRequiredService<ILogger<UpdateCatalogRepository>>()));
                services.AddScoped<IDeleteCatalogRepository>(provider => new DeleteCatalogRepository(provider.GetRequiredService<IDbConnectionFactory>(), provider.GetRequiredService<ValidateCatalogService>(), provider.GetRequiredService<ILogger<DeleteCatalogRepository>>()));
                services.AddTransient<QueryCatalogService>();
                services.AddTransient<CreateCatalogService>();
                services.AddTransient<UpdateCatalogService>();
                services.AddTransient<DeleteCatalogService>();

                // Registro de todas las estrategias
                services.AddTransient<GetCatalogService>();
                services.AddTransient<PostCatalogService>();
                services.AddTransient<PutCatalogService>();
                services.AddTransient<RemoveCatalogService>();

                // AutoMapper
                services.AddAutoMapper(cfg =>
                {
                    // Agrega más configuraciones de mapeo si es necesario
                    cfg.CreateMap<Business, BusinessDto>();
                    cfg.CreateMap<BusinessGroup, BusinessGroupDto>();
                    cfg.CreateMap<BusinessType, BusinessTypeDto>();
                    cfg.CreateMap<ClientIntegration, ClientIntegrationDto>();
                    cfg.CreateMap<ClientType, ClientTypeDto>();
                    cfg.CreateMap<CostCenter, CostCenterDto>();
                    cfg.CreateMap<CurrencyType, CurrencyTypeDto>();
                    cfg.CreateMap<CustomerContact, CustomerContactDto>();
                    cfg.CreateMap<Heading, HeadingDto>()
                    .ForMember(dest => dest.RegisterUser, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.RegisterUser ?? string.Empty)))
                    .ForMember(dest => dest.UpdateUser, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.UpdateUser ?? string.Empty)));
                    cfg.CreateMap<Methodology, MethodologyDto>();
                    cfg.CreateMap<Percentage, PercentageDto>()
                    .ForMember(dest => dest.RegisterUser, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.RegisterUser ?? string.Empty)))
                    .ForMember(dest => dest.UpdateUser, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.UpdateUser ?? string.Empty)));
                    cfg.CreateMap<Process, ProcessDto>();
                    cfg.CreateMap<ProjectManager, ProjectManagerDto>();
                    cfg.CreateMap<SavingsType, SavingsTypeDto>()
                    .ForMember(dest => dest.UserCreation, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.UserCreation ?? string.Empty)))
                    .ForMember(dest => dest.UserModification, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.UserModification ?? string.Empty)));
                    cfg.CreateMap<Society, SocietyDto>();
                    cfg.CreateMap<Status, StatusDto>();
                    cfg.CreateMap<StudyType, StudyTypeDto>();
                    cfg.CreateMap<User, UserDto>()
                    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.UserId ?? string.Empty)))
                    .ForMember(dest => dest.RegisterUser, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.RegisterUser ?? string.Empty)))
                    .ForMember(dest => dest.UpdateUser, opt => opt.MapFrom(src => src.Encrypt(securityKeys ?? new SecurityKeys(), src.UpdateUser ?? string.Empty)));
                    cfg.CreateMap<UserType, UserTypeDto>();
                    cfg.CreateMap<Zone, ZoneDto>();
                    cfg.CreateMap<BillingType, BillingTypeDto>();
                    cfg.CreateMap<IntegratorBoardMeeting, IntegratorBoardMeetingDto>();
                    cfg.CreateMap<IntegratorBoardMeetingLog, IntegratorBoardMeetingLogDto>();
                });
                #endregion
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Error al conectar con la base de datos.", nameof(ex.Message));
            }
        }
    }
}
