using CleanArchitecture.Domain;
using System.Text.Json.Serialization;

namespace CleanArchitecture.Domain.AggregateModels.BasketModels
{
    public class BasketItem
    {
        [JsonPropertyName("productId")]
        public int ProductId { get; set; }

        [JsonPropertyName("productName")]
        public string ProductName { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("pictureUrl")]
        public string? PictureUrl { get; set; }

        [JsonPropertyName("category")]
        public string? Category { get; set; }

        public BasketItem() { }

        public BasketItem(int productId, string productName, decimal price, int quantity,
            string? pictureUrl = null, string? category = null)
        {
            ProductId = productId;
            ProductName = productName;
            Price = price;
            Quantity = quantity;
            PictureUrl = pictureUrl;
            Category = category;
        }

        public void SetQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity must be greater than zero");

            Quantity = quantity;
        }

        public void AddQuantity(int quantity)
        {
            if (quantity <= 0)
                throw new DomainException("Quantity to add must be greater than zero");

            Quantity += quantity;
        }

        public decimal GetTotalPrice()
        {
            return Price * Quantity;
        }
    }
}
