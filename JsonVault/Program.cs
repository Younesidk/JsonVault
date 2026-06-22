using System.Text.Json;
using System.Text.Json.Serialization;
using JsonVault.Models;

var options = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
};

var product1 = new Product(1,"Xbox",500,"Consoles",["Console","Microsoft"],DateTime.Now);

var product2 = new Product(2,"PS5",600,"Consoles",["Console","Sony"],DateTime.Now);

var product3 = new Product(3, "Nintendo Switch", 400, "Hand held Console", ["Console,Nintendo"], DateTime.Now);

var products = new List<Product> { product1, product2, product3 };

var json = JsonSerializer.Serialize(products,options);

var filename = "products.json";

if (!File.Exists(filename))
{
    File.WriteAllText(filename,json);
}

var fileJson = File.ReadAllText(filename);

List<Product> productsFromFile = JsonSerializer.Deserialize<List<Product>>(fileJson, options);

Console.WriteLine("Products from file : \n");

json = JsonSerializer.Serialize(productsFromFile, options);

Console.WriteLine(json);

using var doc = JsonDocument.Parse(json);

JsonElement root = doc.RootElement;

string name = root[0].GetProperty("productName").GetString();

Console.WriteLine($"First Product name is : {name}");