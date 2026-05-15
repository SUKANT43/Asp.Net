public static class ProductEndpointExtensions
{
    public static void MapProductEndpoints(
        this WebApplication app)
    {
        var api = app.MapGroup("/api/v1");

        api.MapGet("/products", async (
            IProductService service,
            int page = 1,
            int pageSize = 20) =>
        {
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (products, totalCount) =
                await service.GetPagedAsync(
                    page,
                    pageSize);

            var totalPages =
                (int)Math.Ceiling(
                    totalCount /
                    (double)pageSize);

            return Results.Ok(new
            {
                data = products.Select(p =>
                    new ProductResponse(
                        p.Id,
                        p.Name,
                        p.Description,
                        p.Price,
                        p.Stock,
                        p.Category,
                        p.CreatedAt,
                        p.UpdatedAt
                    )),
                pagination = new
                {
                    page,
                    pageSize,
                    totalPages,
                    totalCount,
                    hasNext = page < totalPages,
                    hasPrevious = page > 1
                }
            });
        });

        api.MapGet("/products/{id:int}",
        async (
            int id,
            IProductService service) =>
        {
            var product =
                await service.GetByIdAsync(id);

            return product is null
                ? Results.NotFound()
                : Results.Ok(
                    new ProductResponse(
                        product.Id,
                        product.Name,
                        product.Description,
                        product.Price,
                        product.Stock,
                        product.Category,
                        product.CreatedAt,
                        product.UpdatedAt
                    ));
        });

        api.MapPost("/products",
        async (
            CreateProductRequest request,
            IProductService service) =>
        {
            var product =
                await service.CreateAsync(request);

            return Results.Created(
                $"/api/v1/products/{product.Id}",
                product);
        });

        api.MapPut("/products/{id:int}",
        async (
            int id,
            UpdateProductRequest request,
            IProductService service) =>
        {
            var updated =
                await service.UpdateAsync(
                    id,
                    request);

            return updated is null
                ? Results.NotFound()
                : Results.NoContent();
        });

        api.MapPatch("/products/{id:int}",
        async (
            int id,
            PatchProductRequest request,
            IProductService service) =>
        {
            var updated =
                await service.PatchAsync(
                    id,
                    request);

            return updated is null
                ? Results.NotFound()
                : Results.NoContent();
        });

        api.MapDelete("/products/{id:int}",
        async (
            int id,
            IProductService service) =>
        {
            var deleted =
                await service.DeleteAsync(id);

            return deleted
                ? Results.NoContent()
                : Results.NotFound();
        });
    }
}