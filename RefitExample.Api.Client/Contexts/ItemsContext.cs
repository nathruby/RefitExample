using RefitExample.Api.Client.Models;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Refit.Documentation;

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Item))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(Item[]))]
[JsonSerializable(typeof(List<Item>))]
internal sealed partial class ItemJsonContext : JsonSerializerContext;