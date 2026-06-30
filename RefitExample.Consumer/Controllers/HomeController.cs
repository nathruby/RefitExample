using Microsoft.AspNetCore.Mvc;
using Refit;
using RefitExample.Api.Client.Interfaces;
using RefitExample.Api.Client.Models;
using RefitExample.Consumer.Models;
using System.Diagnostics;

namespace RefitExample.Consumer.Controllers
{
    public class HomeController : Controller
    {
        public IItemsApi _itemsApi;

        public HomeController(IItemsApi itemsApi)
        {
            _itemsApi = itemsApi;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Get("/items")]
        public async Task<IActionResult> AllItems()
        {
            var results = await _itemsApi.GetAll();
            var model = new AllItemsModel
            {
                Items = results
            };

            return View(model);
        }

        [Get("/items/{id}")]
        public async Task<IActionResult> SingleItem(int id)
        {
            var results = await _itemsApi.GetById(id);
            var model = new SingleItemModel
            {
                Item = results
            };

            return View(model);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }

    public class AllItemsModel
    {
        public List<Item> Items { get; set; } = new List<Item>();
    }

    public class SingleItemModel
    {
        public Item Item { get; set; } = new Item();
    }
}
