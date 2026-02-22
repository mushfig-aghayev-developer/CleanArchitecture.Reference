using CleanArchitecture.Domain.SeedWork;
using CleanArchitecture.Domain;
using CleanArchitecture.Domain.AggregateModels.BasketModels;
using CleanArchitecture.Domain.SeedWork;
using System.Text.Json.Serialization;

namespace CleanArchitecture.Domain.AggregateModels.BasketModels
{
    public class CustomerBasket : IAggregateRoot
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("items")]
        public List<BasketItem> Items { get; set; } = new();

        public CustomerBasket() { }

        public CustomerBasket(string id)
        {
            Id = id;
        }

        public void AddItem(BasketItem item)
        {
            if (item == null)
                throw new DomainException("Basket item cannot be null");

            var existingItem = Items.FirstOrDefault(x => x.ProductId == item.ProductId);
            if (existingItem != null)
            {
                existingItem.AddQuantity(item.Quantity);
            }
            else
            {
                Items.Add(item);
            }
        }

        public void RemoveItem(int productId)
        {
            var item = Items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void DecreaseItemQuantity(int productId, int quantity)
        {
            var item = Items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                var newQuantity = item.Quantity - quantity;
                if (newQuantity <= 0)
                {
                    Items.Remove(item);
                }
                else
                {
                    item.SetQuantity(newQuantity);
                }
            }
        }

        public void UpdateItemQuantity(int productId, int quantity)
        {
            var item = Items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.SetQuantity(quantity);
            }
        }

        public void ClearBasket()
        {
            Items.Clear();
        }

        public decimal GetTotal()
        {
            return Items.Sum(x => x.Price * x.Quantity);
        }

        public int GetTotalItems()
        {
            return Items.Sum(x => x.Quantity);
        }
    }
}
