using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StoreApp.Entities.Models;

namespace StoreApp.Repositories.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.ProductId);
            builder.Property(p => p.ProductName).IsRequired();
            builder.Property(p => p.Price).IsRequired();

            builder.HasData(
                new Product { ProductId = 1, CategoryId = 2, ImageUrl = "/images/computer.jpg", ProductName = "Computer", Price = 17000,ShowCase = false },
                new Product { ProductId = 2, CategoryId = 2, ImageUrl = "/images/keyBoard.jpg", ProductName = "KeyBoard", Price = 20,ShowCase = false },
                new Product { ProductId = 3, CategoryId = 2, ImageUrl = "/images/mouse.jpg", ProductName = "Mouse", Price = 30,ShowCase = false },
                new Product { ProductId = 4, CategoryId = 1, ImageUrl = "/images/kitap.jpg", ProductName = "History", Price = 20 ,ShowCase = false},
                new Product { ProductId = 5, CategoryId = 1, ImageUrl = "/images/airpods.jpg", ProductName = "Kulaklık", Price = 2500,ShowCase = false },
                new Product { ProductId = 6, CategoryId = 1, ImageUrl = "/images/fotografMakine.jpg", ProductName = "Fotoğraf Makinesi", Price = 25000,ShowCase = true },
                new Product { ProductId = 7, CategoryId = 1, ImageUrl = "/images/tv.jpg", ProductName = "Televizyon", Price = 50000 ,ShowCase = true},
                new Product { ProductId = 8, CategoryId = 2, ImageUrl = "/images/roman.jpg", ProductName = "Roman", Price = 200,ShowCase = true }
            );
        }
    }
}



