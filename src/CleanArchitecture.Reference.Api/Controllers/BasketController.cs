using Microsoft.AspNetCore.Mvc;
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.AggregateModels.BasketModels;
using CleanArchitecture.WebApi.Swagger;
using Swashbuckle.AspNetCore.Filters;

namespace CleanArchitecture.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class BasketController : ControllerBase
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IProductRepository _productRepository;
        private readonly ILogger<BasketController> _logger;

        public BasketController(
            IBasketRepository basketRepository,
            IProductRepository productRepository,
            ILogger<BasketController> logger)
        {
            _basketRepository = basketRepository;
            _productRepository = productRepository;
            _logger = logger;
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(CustomerBasket), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(CustomerBasketResponseExample))]
        public async Task<ActionResult<CustomerBasket>> GetBasket([FromRoute] string id = "developer")
        {
            _logger.LogInformation("Getting basket: {BasketId}", id);
            var basket = await _basketRepository.GetBasketAsync(id);

            return basket ?? new CustomerBasket(id);
        }

        [HttpPost("addItem/{basketId=developer}")]
        [ProducesResponseType(typeof(CustomerBasket), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [SwaggerRequestExample(typeof(AddItemRequest), typeof(AddItemRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(CustomerBasketResponseExample))]
        public async Task<ActionResult<CustomerBasket>> AddItemToBasket(
            [FromRoute] string basketId = "developer",
            [FromBody] AddItemRequest request = null!)
        {
            // Validate input
            if (request == null)
                return BadRequest(new { error = "Request cannot be null." });

            if (request.ProductId <= 0)
                return BadRequest(new { error = "ProductId must be greater than 0." });

            if (request.Quantity <= 0)
                return BadRequest(new { error = "Quantity must be greater than 0." });

            // Validate product exists in database
            var product = await _productRepository.GetProductByIdWithCategoryAsync(request.ProductId);

            if (product == null)
                return BadRequest(new { error = $"Product with Id '{request.ProductId}' does not exist." });

            _logger.LogInformation("Adding item to basket: {BasketId}, ProductId: {ProductId}", basketId, request.ProductId);

            // Get existing basket or create new one
            var basket = await _basketRepository.GetBasketAsync(basketId);

            if (basket == null)
            {
                basket = new CustomerBasket(basketId);
            }

            // Create basket item from product data
            var basketItem = new BasketItem(
                productId: product.Id,
                productName: product.Name,
                price: product.Price.Amount,
                quantity: request.Quantity,
                pictureUrl: product.ProductPicture,
                category: product.Category?.Name
            );

            // Add item to basket (will increase quantity if product already exists)
            basket.AddItem(basketItem);

            // Persist the updated basket
            var updatedBasket = await _basketRepository.UpdateBasketAsync(basket);

            if (updatedBasket == null)
                return BadRequest(new { error = "Failed to add item to basket." });

            _logger.LogInformation("Item added successfully to basket: {BasketId}", basketId);
            return Ok(updatedBasket);
        }

        [HttpDelete("removeItem")]
        [ProducesResponseType(typeof(CustomerBasket), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [SwaggerRequestExample(typeof(RemoveItemRequest), typeof(RemoveItemRequestExample))]
        [SwaggerResponseExample(StatusCodes.Status200OK, typeof(CustomerBasketResponseExample))]
        public async Task<ActionResult<CustomerBasket>> RemoveItemFromBasket(
            [FromBody] RemoveItemRequest request)
        {
            // Validate input
            if (request == null)
                return BadRequest(new { error = "Request cannot be null." });

            if (string.IsNullOrWhiteSpace(request.Id))
                return BadRequest(new { error = "Basket Id is required." });

            if (request.ProductId <= 0)
                return BadRequest(new { error = "ProductId must be greater than 0." });

            if (request.Quantity <= 0)
                return BadRequest(new { error = "Quantity must be greater than 0." });

            _logger.LogInformation("Removing {Quantity} of product {ProductId} from basket: {BasketId}",
                request.Quantity, request.ProductId, request.Id);

            var basket = await _basketRepository.GetBasketAsync(request.Id);

            if (basket == null)
            {
                _logger.LogInformation("Basket not found: {BasketId}", request.Id);
                return BadRequest(new { error = $"Basket '{request.Id}' not found." });
            }

            var existingItem = basket.Items.FirstOrDefault(x => x.ProductId == request.ProductId);
            if (existingItem == null)
            {
                _logger.LogInformation("Product {ProductId} not found in basket {BasketId}", request.ProductId, request.Id);
                return BadRequest(new { error = $"Product with Id '{request.ProductId}' not found in basket." });
            }

            // Decrease quantity (will remove item if quantity becomes 0 or less)
            basket.DecreaseItemQuantity(request.ProductId, request.Quantity);

            var updatedBasket = await _basketRepository.UpdateBasketAsync(basket);

            if (updatedBasket == null)
                return BadRequest(new { error = "Failed to remove item from basket." });

            _logger.LogInformation("Item quantity decreased successfully in basket: {BasketId}", request.Id);
            return Ok(updatedBasket);
        }

        [HttpDelete("{id=developer}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteBasket(string id = "developer")
        {
            _logger.LogInformation("Deleting basket: {BasketId}", id);
            var deleted = await _basketRepository.DeleteBasketAsync(id);

            if (!deleted)
                return NotFound();

            return NoContent();
        }

        [HttpGet("users")]
        [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
        public ActionResult<IEnumerable<string>> GetUsers()
        {
            _logger.LogInformation("Getting all basket users");
            var users = _basketRepository.GetUsers();
            return Ok(users);
        }
    }

    public class AddItemRequest
    {
        public int ProductId { get; set; } = 1;
        public int Quantity { get; set; } = 1;
    }

    public class RemoveItemRequest
    {
        public string Id { get; set; } = "developer";
        public int ProductId { get; set; } = 1;
        public int Quantity { get; set; } = 1;
    }
}
