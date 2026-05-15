using System.ComponentModel.DataAnnotations;

    public record ProductDTO(
        [property:Required] Guid Id,
        [property: Required] string Name,

        [property: Required]
        string Description,

        [property: Range(1, int.MaxValue)]
        int Stock,

        [property: Range(0.01, 999999999)]
        decimal Price
    );
