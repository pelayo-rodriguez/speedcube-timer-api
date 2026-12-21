using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Infrastructure;
using SpeedCubeTimerAPI.Repository.Persistence;
using SpeedCubeTimerAPI.Repository.Repositories;
using SpeedCubeTimerAPI.Service.Cubes;
using SpeedCubeTimerAPI.Service.Sessions;
using SpeedCubeTimerAPI.Service.Times;
using SpeedCubeTimerAPI.Service.Users;

namespace SpeedCubeTimerAPI.Extensions;

public static class DependencyInjection
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddSpeedCubeTimerApi(string connectionString)
        {
            services.AddSingleton(TimeProvider.System);
            
            // One DbContext per request, shared by the repositories and the unit of work
            services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
            services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<AppDbContext>());

            services.AddScoped<ICubeRepository, EfCubeRepository>();
            services.AddScoped<ISessionRepository, EfSessionRepository>();
            services.AddScoped<ITimeRepository, EfTimeRepository>();
            services.AddScoped<IUserRepository, EfUserRepository>();

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUser, HttpCurrentUser>();

            services.AddScoped<UserService>();
            services.AddScoped<CubeService>();
            services.AddScoped<SessionService>();
            services.AddScoped<TimeService>();
            
            return services;
        }

        public IServiceCollection AddJwtAuthentication(IConfiguration auth, bool requireHttps)
        {
            var authority = auth["Authority"] ?? throw new InvalidOperationException("Missing Auth:Authority");
            var audience = auth["Audience"] ?? throw new InvalidOperationException("Missing Auth:Audience");

            services.AddAuthentication().AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.TokenValidationParameters.ValidIssuer = authority;
                options.MetadataAddress = auth["MetadataAddress"]!;
                options.RequireHttpsMetadata = requireHttps;
                options.MapInboundClaims = false;
            });
            services.AddAuthorization();
            
            return services;
        }
    }
}