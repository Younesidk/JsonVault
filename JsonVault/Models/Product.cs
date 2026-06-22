using System.Text.Json.Serialization;

namespace JsonVault.Models;

public class Product
{
    public int Id { get; set; }
    [JsonPropertyName("productName")]
    public string Name { get; set; }
    public double Price { get; set; }
    public string Category { get; set; }
    public List<string> Tags { get; set; }
    [JsonIgnore]
    public DateTime CreatedAt { get; set; }

    public Product(int id, string name, double price, string category, List<string> tags, DateTime createdAt)
    {
        Id = id;
        Name = name;
        Price = price;
        Category = category;
        Tags = tags;
        CreatedAt = createdAt;
    }
}