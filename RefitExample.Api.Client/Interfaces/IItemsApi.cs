using Refit;
using RefitExample.Api.Client.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RefitExample.Api.Client.Interfaces
{
    public interface IItemsApi
    {
        [Get("/api/items")]
        public Task<List<Item>> GetAll();

        [Get("/api/items/{id}")]
        public Task<Item> GetById(int id);
    }
}
