using Microsoft.AspNetCore.Http.HttpResults;

namespace RefitExample.Api.Handlers
{
    public class HealthHandler
    {
        public async static Task<Results<Ok, BadRequest>> GetForecast()
        {
            return TypedResults.Ok();
        }
    }
}
