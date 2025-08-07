using StoreApp.Entities.Models;
using System.ComponentModel.DataAnnotations;

namespace StoreApp.Entities.Dtos
{
    public record ProductDto
    {
        // immutable , değiştirilemez old için set ifadeleri kaldırıldı.
        public int ProductId { get; init; }

        [Required(ErrorMessage = "Product name is required")]
        public string? ProductName { get; init; } = string.Empty;

        [Required(ErrorMessage = "Price name is required")]
        public decimal Price { get; init; }

        public int? CategoryId { get; init; }
        public String? Summary { get; init; } = String.Empty;

        public String? ImageUrl { get; set; }

    }
}
