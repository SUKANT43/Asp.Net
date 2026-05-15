public static class EndpointExtensions
{
    public static void MapProductEndpoints(this WebApplication app)
    {
        var api = app.MapGroup("/api/v1");

        api.MapGet("/products", async (
            IProductService service,
            int page = 1,
            int pageSize = 20) =>
        {
            pageSize = Math.Clamp(pageSize, 1, 100);

            var (products, totalCount) =
                await service.GetPagedAsync(page, pageSize);

            var totalPages =
                (int)Math.Ceiling(totalCount / (double)pageSize);

            return Results.Ok(new
            {
                data = products.Select(p => new ProductResponse(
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
        })
        .WithName("GetProducts")
        .WithSummary("Get all products with pagination")
        .WithTags("Products");
    }
}