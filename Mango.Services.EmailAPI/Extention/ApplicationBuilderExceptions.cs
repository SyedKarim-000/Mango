using Mango.Services.EmailAPI.Messaging;
using System.Diagnostics.Contracts;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;

namespace Mango.Services.EmailAPI.Extention
{
    public static class ApplicationBuilderExceptions
    {
        public static IAzureServiceBusConsumer ServiceBusConsumer { get; set; }
        public static IApplicationBuilder UseAzureServiceBusConsumer(this IApplicationBuilder app)
        {
            ServiceBusConsumer = app.ApplicationServices.GetService<IAzureServiceBusConsumer>()!;

            var HostAppliactionLife = app.ApplicationServices.GetService<IHostApplicationLifetime>();

            HostAppliactionLife.ApplicationStarted.Register(OnStart);
            HostAppliactionLife.ApplicationStopped.Register(OnStop);
            return app;
        }

        private static void OnStop()
        {
            ServiceBusConsumer.Stop();
        }

        private static void OnStart()
        {
            ServiceBusConsumer.Start();
        }
    }
}