using CleanArchitecture.Domain.AggregateModels.BasketModels;
using CleanArchitecture.WebApi.Controllers;
using Swashbuckle.AspNetCore.Filters;

namespace CleanArchitecture.WebApi.Swagger
{
    public class CustomerBasketResponseExample : IExamplesProvider<CustomerBasket>
    {
        public CustomerBasket GetExamples()
        {
            var basket = new CustomerBasket("developer");

            basket.Items.Add(new BasketItem(
                productId: 1,
                productName: "Laptop",
                price: 1299.99m,
                quantity: 1,
                pictureUrl: null,
                category: "Electronics"
            ));

            return basket;
        }
    }

    public class AddItemRequestExample : IExamplesProvider<AddItemRequest>
    {
        public AddItemRequest GetExamples()
        {
            return new AddItemRequest
            {
                ProductId = 1,
                Quantity = 1
            };
        }
    }

    public class RemoveItemRequestExample : IExamplesProvider<RemoveItemRequest>
    {
        public RemoveItemRequest GetExamples()
        {
            return new RemoveItemRequest
            {
                Id = "developer",
                ProductId = 1,
                Quantity = 1
            };
        }
    }
}
