using ProductManagementAPI.Models;

namespace ProductManagementAPI.Services
{
    /// <summary>
    /// Defines the contract for all product business-logic operations.
    /// </summary>
    public interface IProductService
    {
        /// <summary>Returns all products.</summary>
        Task<IEnumerable<Product>> GetAllProductsAsync();

        /// <summary>Returns a single product by its ID, or <c>null</c> if not found.</summary>
        Task<Product?> GetProductByIdAsync(int id);

        /// <summary>Creates and persists a new product.</summary>
        Task<Product> CreateProductAsync(Product product);

        /// <summary>
        /// Updates an existing product. Returns the updated entity, or <c>null</c> if not found.
        /// </summary>
        Task<Product?> UpdateProductAsync(int id, Product product);

        /// <summary>Deletes a product. Returns <c>true</c> on success, <c>false</c> if not found.</summary>
        Task<bool> DeleteProductAsync(int id);

        /// <summary>Returns all products whose category matches the given value (case-insensitive).</summary>
        Task<IEnumerable<Product>> SearchByCategoryAsync(string category);
    }
}
