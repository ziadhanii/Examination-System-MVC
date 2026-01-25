using ExaminationSystem.Interfaces;
using ExaminationSystem.Services;

namespace ExaminationSystem;

public static class DependencyInjection
{
    public static IServiceCollection AddDependencies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddMvcServices();
        services.AddDatabase(configuration);
        services.AddIdentityServices();
        services.AddCookieServices();
        services.AddApplicationServices();
        services.AddAutoMapperServices();

        return services;
    }

    private static IServiceCollection AddMvcServices(
        this IServiceCollection services)
    {
        services.AddControllersWithViews();
        return services;
    }

    private static IServiceCollection AddDatabase(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ExaminationSystemDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        return services;
    }

    private static IServiceCollection AddIdentityServices(
        this IServiceCollection services)
    {
        services
            .AddIdentity<User, IdentityRole<int>>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;

                options.User.RequireUniqueEmail = true;
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<ExaminationSystemDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }


    private static IServiceCollection AddCookieServices(
        this IServiceCollection services)
    {
        services.ConfigureApplicationCookie(options =>
        {
            options.LoginPath = "/Account/Login";
            options.LogoutPath = "/Account/Logout";
            options.AccessDeniedPath = "/Account/AccessDenied";
            options.ExpireTimeSpan = TimeSpan.FromHours(24);
            options.SlidingExpiration = true;
        });

        return services;
    }

    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        await DbSeeder.SeedRolesAndAdminAsync(scope.ServiceProvider);
    }

    private static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        services.AddScoped<ICourseService, CourseService>();
        services.AddScoped<ITrackService, TrackService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITopicService, TopicService>();


        return services;
    }

    private static IServiceCollection AddAutoMapperServices(
        this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(MappingProfile).Assembly);
        return services;
    }
}