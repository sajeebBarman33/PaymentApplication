using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Domain.Interfaces;
using Payment.Infrastructure.Data;
using Payment.Infrastructure.Repository;
using Payment.Infrastructure.Services;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Payment.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<ApplicationDbContext>(opt =>
                opt.UseSqlServer(config.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IIdempotencyRepository, IdempotencyRepository>();

            services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(config.GetConnectionString("Redis")!));
            services.AddSingleton<IDistributedLock, RedisDistributedLock>();

            //services.AddHttpClient<IPaymentGateway, PaymentGatewayClient>(client =>
            //{
            //     client.BaseAddress = new Uri(config["PaymentGateway:BaseUrl"]!);
            //     client.Timeout = TimeSpan.FromSeconds(15);

            //});

            services.AddScoped<IPaymentGateway, FakePaymentGateway>();

            return services;
        }
    }
}
