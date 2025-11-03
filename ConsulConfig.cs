using Consul;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

namespace LibrarySOA.Common
{
    public static class ConsulConfig
    {
        public static void AddConsulConfig(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConsulClient, ConsulClient>(p => new ConsulClient(cfg =>
            {
                var address = configuration["Consul:Host"] ?? "http://localhost:8500";
                cfg.Address = new Uri(address);
            }));
        }

        public static void UseConsul(this IApplicationBuilder app, IHostApplicationLifetime lifetime, IConfiguration configuration)
        {
            var consulClient = app.ApplicationServices.GetRequiredService<IConsulClient>();

            var serviceName = configuration["Consul:ServiceName"];
            var servicePort = int.Parse(configuration["Consul:ServicePort"] ?? "0");
            var serviceHost = configuration["Consul:ServiceHost"] ?? "localhost";

            var registration = new AgentServiceRegistration()
            {
                ID = $"{serviceName}-{Guid.NewGuid()}",
                Name = serviceName,
                Address = serviceHost,
                Port = servicePort,
                Check = new AgentServiceCheck
                {
                    HTTP = $"http://{serviceHost}:{servicePort}/health",
                    Interval = TimeSpan.FromSeconds(10),
                    Timeout = TimeSpan.FromSeconds(5),
                    DeregisterCriticalServiceAfter = TimeSpan.FromMinutes(1)
                }
            };

            try
            {
                consulClient.Agent.ServiceRegister(registration).Wait();
                Console.WriteLine($"✅ [Consul] Registered {registration.Name} at {registration.Address}:{registration.Port}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ [Consul] Register failed: {ex.Message}");
            }

            lifetime.ApplicationStopping.Register(() =>
            {
                try
                {
                    consulClient.Agent.ServiceDeregister(registration.ID).Wait();
                    Console.WriteLine($"🧹 [Consul] Deregistered {registration.Name}");
                }
                catch { }
            });
        }
    }
}
