using Microsoft.AspNetCore.Http.HttpResults;
using RefitExample.Api.Client.Models;
using RefitExample.Api.Handlers;

namespace RefitExample.Api.Extensions
{
    public static class EndpointExtensions
    {
        public static void AddHealthEndpoints(this IEndpointRouteBuilder routeGroup)
        {
            var endpoints = routeGroup.MapGroup("/api/health");

            endpoints.MapGet("", HealthHandler.GetForecast)
                .Produces<Ok>()
                .ProducesProblem(400);
        }

        public static void AddItemsEndpoints(this IEndpointRouteBuilder routeGroup)
        {
            var endpoints = routeGroup.MapGroup("/api/items");

            endpoints.MapGet("", ItemsHandler.GetItems)
                .Produces<List<Item>>()
                .ProducesProblem(400);

            endpoints.MapGet("/{id}", ItemsHandler.GetItem)
                .Produces<Item>()
                .ProducesProblem(400);
        }
    }
}
