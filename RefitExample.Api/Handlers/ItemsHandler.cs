using Microsoft.AspNetCore.Http.HttpResults;
using RefitExample.Api.Client.Interfaces;
using RefitExample.Api.Client.Models;

namespace RefitExample.Api.Handlers
{
    public class ItemsHandler
    {
        public async static Task<Results<Ok<List<Item>>, BadRequest>> GetItems(IItemsApi _itemsApi)
        {
            var results = await _itemsApi.GetAll();

            return TypedResults.Ok(results);
        }

        public async static Task<Results<Ok<Item>, BadRequest>> GetItem(IItemsApi _itemsApi, int id)
        {
            var results = await _itemsApi.GetById(id);

            return TypedResults.Ok(results);
        }
    }
}
