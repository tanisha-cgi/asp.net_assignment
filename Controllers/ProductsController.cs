using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Models;
using ProductManagementAPI.Services;

namespace ProductManagementAPI.Controllers
{
    /// <summary>Manages product catalogue CRUD and search operations.</summary>
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(IProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger         = logger;
        }

        // ── GET api/products ───────────────────────────────────────────────────

        /// <summary>Retrieves all products.</summary>
        /// <returns>A list of all products.</returns>
        /// <response code="200">Returns the full product list.</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // ── GET api/products/{id} ──────────────────────────────────────────────

        /// <summary>Retrieves a single product by its ID.</summary>
        /// <param name="id">The product ID.</param>
        /// <returns>The matching product.</returns>
        /// <response code="200">Product found.</response>
        /// <response code="404">Product not found.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product is null)
            {
                _logger.LogWarning("GetById: product with Id {Id} was not found.", id);
                return NotFound(new { message = $"Product with Id {id} was not found." });
            }

            return Ok(product);
        }

        // ── GET api/products/search?category=Electronics ───────────────────────

        /// <summary>Searches products by category (case-insensitive).</summary>
        /// <param name="category">Category name to filter by.</param>
        /// <returns>Products matching the specified category.</returns>
        /// <response code="200">Returns the matching products (may be empty).</response>
        /// <response code="400">Category query parameter is missing.</response>
        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<Product>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<Product>>> Search([FromQuery] string category)
        {
            if (string.IsNullOrWhiteSpace(category))
                return BadRequest(new { message = "The 'category' query parameter is required." });

            var products = await _productService.SearchByCategoryAsync(category);
            return Ok(products);
        }

        // ── POST api/products ──────────────────────────────────────────────────

        /// <summary>Creates a new product.</summary>
        /// <param name="product">Product data.</param>
        /// <returns>The newly created product.</returns>
        /// <response code="201">Product created successfully.</response>
        /// <response code="400">Validation error in the request body.</response>
        [HttpPost]
        [ProducesResponseType(typeof(Product), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Product>> Create([FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _productService.CreateProductAsync(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // ── PUT api/products/{id} ──────────────────────────────────────────────

        /// <summary>Updates an existing product.</summary>
        /// <param name="id">ID of the product to update.</param>
        /// <param name="product">Updated product data.</param>
        /// <returns>The updated product.</returns>
        /// <response code="200">Product updated successfully.</response>
        /// <response code="400">Validation error in the request body.</response>
        /// <response code="404">Product not found.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(Product), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Product>> Update(int id, [FromBody] Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _productService.UpdateProductAsync(id, product);
            if (updated is null)
            {
                _logger.LogWarning("Update: product with Id {Id} was not found.", id);
                return NotFound(new { message = $"Product with Id {id} was not found." });
            }

            return Ok(updated);
        }

        // ── DELETE api/products/{id} ───────────────────────────────────────────

        /// <summary>Deletes a product by its ID.</summary>
        /// <param name="id">ID of the product to delete.</param>
        /// <response code="204">Product deleted successfully.</response>
        /// <response code="404">Product not found.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _productService.DeleteProductAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Delete: product with Id {Id} was not found.", id);
                return NotFound(new { message = $"Product with Id {id} was not found." });
            }

            return NoContent();
        }
    }
}
