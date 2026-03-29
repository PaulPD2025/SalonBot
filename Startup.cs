using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Http;
using Microsoft.Extensions.DependencyInjection;
using SalonBot.AIModule.Interfaces;
using SalonBot.BotCore.Interfaces;
using SalonBot.CalendarModule.Interfaces;
using SalonBot.DataBaseModule.Interfaces;
using SalonBot.Services.Implementations;
using SalonBot.Services.Interfaces;


public class Startup
{
    private readonly IConfiguration _config;

    public Startup(IConfiguration config)
    {
        _config = config;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        // Logging, Configuration, HttpClientFactory
        services.AddLogging();
        services.AddHttpClient();

        // Common Services
        services.AddSingleton<IConfigService, ConfigService>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
        services.AddSingleton<ICacheService, MemoryCacheService>();
        services.AddSingleton<ILoggerService, LoggerService>();
        services.AddSingleton<IHttpService, HttpService>();

        // BotCore
        services.AddScoped<IBotUpdateHandler, BotUpdateHandler>();
        services.AddScoped<ICommandHandler, CommandHandler>();
        services.AddScoped<ICallbackHandler, CallbackHandler>();
        services.AddScoped<IStateManager, StateManager>();
        services.AddScoped<IMessageBuilder, MessageBuilder>();
        services.AddScoped<IMenuService, MenuService>();

        // CalendarModule
        services.AddScoped<ICalendarService, CalendarService>();
        services.AddScoped<ISlotService, SlotService>();
        services.AddScoped<IWorkingHoursProvider, WorkingHoursProvider>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IMasterScheduleRepository, MasterScheduleRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();

        // AIModule
        services.AddScoped<IAIClient, HuggingFaceClient>();
        services.AddScoped<IPromptBuilder, PromptBuilder>();
        services.AddScoped<IStyleRecommendationService, StyleRecommendationService>();
        services.AddScoped<IAIResponseParser, AIResponseParser>();

        // DatabaseModule
        services.AddDbContext<AppDbContext>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IMasterRepository, MasterRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IAIHistoryRepository, AIHistoryRepository>();
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();
    }
}