using APILayer.Filters;
using BusinessLogicLayer.DTO;
using BusinessLogicLayer.ServiceContracts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;

namespace APILayer.Endpoints;

public static class ProductAPIEndpoints
{
    public static IEndpointRouteBuilder MapProductAPIEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/api/products").WithTags("Products");

        // GET /api/products
        products.MapGet("/", async (IProductsService service, CancellationToken ct) =>
                TypedResults.Ok(await service.GetProducts(ct)))
            .WithName("GetProducts")
            .WithSummary("Retrieve all products.");

        // GET /api/products/search/product-id/{productId}
        products.MapGet("/search/product-id/{productId:guid}",
                async Task<Results<Ok<ProductResponse>, NotFound>> (Guid productId, IProductsService service, CancellationToken ct) =>
                {
                    var product = await service.GetProductByCondition(p => p.ProductID == productId, ct);
                    return product is null ? TypedResults.NotFound() : TypedResults.Ok(product);
                })
            .WithName("GetProductById")
            .WithSummary("Retrieve a product by ID.");

        // GET /api/products/search/{searchString}
        products.MapGet("/search/{searchString}", async (string searchString, IProductsService service, CancellationToken ct) =>
                {
                    // Case-insensitive "contains" match on product name or category.
                    var term = searchString.Trim().ToLower();
                    return TypedResults.Ok(await service.GetProductsByCondition(
                        p => p.ProductName.ToLower().Contains(term) || p.Category.ToLower().Contains(term), ct));
                })
            .WithName("SearchProducts")
            .WithSummary("Search products whose name or category contains the search string.");

        // POST /api/products
        products.MapPost("/", async (ProductAddRequest request, IProductsService service, CancellationToken ct) =>
                {
                    var product = await service.AddProduct(request, ct);
                    return TypedResults.Created($"/api/products/search/product-id/{product.ProductID}", product);
                })
            .WithName("AddProduct")
            .WithSummary("Add a new product.")
            .WithValidation<ProductAddRequest>();

        // PUT /api/products
        products.MapPut("/",
                async Task<Results<Ok<ProductResponse>, NotFound>> (ProductUpdateRequest request, IProductsService service, CancellationToken ct) =>
                {
                    var product = await service.UpdateProduct(request, ct);
                    return product is null ? TypedResults.NotFound() : TypedResults.Ok(product);
                })
            .WithName("UpdateProduct")
            .WithSummary("Update an existing product.")
            .WithValidation<ProductUpdateRequest>();

        // DELETE /api/products/{productId}
        products.MapDelete("/{productId:guid}",
                // Returns true in the body: the Angular frontend checks it before going back to the product list.
                async Task<Results<Ok<bool>, NotFound>> (Guid productId, IProductsService service, CancellationToken ct) =>
                    await service.DeleteProduct(productId, ct) ? TypedResults.Ok(true) : TypedResults.NotFound())
            .WithName("DeleteProduct")
            .WithSummary("Delete a product by ID.");

        return app;
    }
}
