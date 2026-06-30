using RefitExample.Api.Client.Interfaces;
using RefitExample.Api.Client.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace RefitExample.Api.Client.Services
{
    public class ItemsApi : IItemsApi
    {
        public static List<Item> _items = new List<Item>
        {
            new Item
            {
                Id = 1,
                Name = "item1",
            },
            new Item
            {
                Id = 2,
                Name = "item2"
            },
            new Item
            {
                Id = 3,
                Name = "item3"
            },
            new Item
            {
                Id = 4,
                Name = "item4"
            },
            new Item
            {
                Id = 5,
                Name = "item5"
            }
        };

        public ItemsApi()
        {
            
        }

        public async Task<List<Item>> GetAll()
        {
            return _items;
        }

        public async Task<Item> GetById(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);

            return item ?? throw new Exception();
        }
    }
}
