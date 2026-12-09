using Microsoft.Extensions.DependencyInjection;
using Refit;
using Refit.Documentation;
using RefitExample.Api.Client.Interfaces;
using RefitExample.Api.Client.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace RefitExample.Api.Client.Extensions
{
    public static class ApiRegistrationExtensions
    {
        public static void RegisterItemsApi(this IServiceCollection services)
        {
            services.AddTransient<IItemsApi, ItemsApi>();
        }

        public static void RegisterItemsApiClient(this IServiceCollection services)
        {
            services.AddRefitGeneratedClient<IItemsApi>(ItemJsonContext.Default)
                .ConfigureHttpClient(x => x.BaseAddress = new Uri("https://localhost:7025"));
        }
    }
}
