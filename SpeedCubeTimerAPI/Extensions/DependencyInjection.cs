using Microsoft.EntityFrameworkCore;
using SpeedCubeTimerAPI.Domain.Interfaces;
using SpeedCubeTimerAPI.Repository.Persistence;
using SpeedCubeTimerAPI.Repository.Repositories;
using SpeedCubeTimerAPI.Service.Cubes;
using SpeedCubeTimerAPI.Service.Sessions;
using SpeedCubeTimerAPI.Service.Times;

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

            services.AddScoped<CubeService>();
            services.AddScoped<SessionService>();
            services.AddScoped<TimeService>();
            
            return services;
        }
    }
}