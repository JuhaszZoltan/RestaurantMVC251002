using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RestaurantMVC251002.Models;

namespace RestaurantMVC251002.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<ProductIngredient> ProductIngredients { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ProductIngredient>()
                .HasKey(pi => new { pi.ProductId, pi.IngredientId });

            builder.Entity<ProductIngredient>()
                .HasOne(pi => pi.Product)
                .WithMany(p => p.ProductIngredients)
                .HasForeignKey(pi => pi.ProductId);

            builder.Entity<ProductIngredient>()
                .HasOne(pi => pi.Ingredient)
                .WithMany(i => i.ProductIngredients)
                .HasForeignKey(pi => pi.IngredientId);

            //seed data
            builder.Entity<Category>().HasData(
                new Category { CategoryId = 1, Name = "Appetizer" },
                new Category { CategoryId = 2, Name = "Entree" },
                new Category { CategoryId = 3, Name = "Side Dish" },
                new Category { CategoryId = 4, Name = "Dessert" },
                new Category { CategoryId = 5, Name = "Beverage" });

            builder.Entity<Ingredient>().HasData(
                new Ingredient { IngredientId = 1, Name = "ground beef" },
                new Ingredient { IngredientId = 2, Name = "hamburger bun" },
                new Ingredient { IngredientId = 3, Name = "lettuce" },
                new Ingredient { IngredientId = 4, Name = "cheddar cheese" },
                new Ingredient { IngredientId = 5, Name = "onion slice" },
                new Ingredient { IngredientId = 6, Name = "pickle" },
                new Ingredient { IngredientId = 7, Name = "bacon" },
                new Ingredient { IngredientId = 8, Name = "ketchup" },
                new Ingredient { IngredientId = 9, Name = "mustard" },
                new Ingredient { IngredientId = 10, Name = "mayonnaise" },
                new Ingredient { IngredientId = 11, Name = "jalapeno" },
                new Ingredient { IngredientId = 12, Name = "chicken breast" },
                new Ingredient { IngredientId = 13, Name = "fish fingers" },
                new Ingredient { IngredientId = 14, Name = "egg" },
                new Ingredient { IngredientId = 15, Name = "tomato" });

            builder.Entity<Product>().HasData(
                new Product
                {
                    ProductId = 1,
                    Name = "Beefburger",
                    Description = "classic hamburger with beef",
                    Price = 3.65m,
                    Stock = 100,
                    CategoryId = 2,
                },
                new Product
                {
                    ProductId = 2,
                    Name = "Fish burger",
                    Description = "fish main course",
                    Price = 4.59m,
                    Stock = 50,
                    CategoryId = 2,
                },
                new Product
                {
                    ProductId = 3,
                    Name = "Chicken burger",
                    Description = "light main course with poultry",
                    Price = 6.60m,
                    Stock = 80,
                    CategoryId = 2,
                });

            builder.Entity<ProductIngredient>().HasData(
                //beef-hamburger
                new ProductIngredient { ProductId = 1, IngredientId = 1 },
                new ProductIngredient { ProductId = 1, IngredientId = 2 },
                new ProductIngredient { ProductId = 1, IngredientId = 3 },
                new ProductIngredient { ProductId = 1, IngredientId = 5 },
                new ProductIngredient { ProductId = 1, IngredientId = 6 },
                new ProductIngredient { ProductId = 1, IngredientId = 8 },
                new ProductIngredient { ProductId = 1, IngredientId = 10 },
                new ProductIngredient { ProductId = 1, IngredientId = 15 },
                //fish-hamburger
                new ProductIngredient { ProductId = 2, IngredientId = 2 },
                new ProductIngredient { ProductId = 2, IngredientId = 3 },
                new ProductIngredient { ProductId = 2, IngredientId = 10 },
                new ProductIngredient { ProductId = 2, IngredientId = 13 },
                new ProductIngredient { ProductId = 2, IngredientId = 14 },
                //chicken-hamburger
                new ProductIngredient { ProductId = 3, IngredientId = 2 },
                new ProductIngredient { ProductId = 3, IngredientId = 3 },
                new ProductIngredient { ProductId = 3, IngredientId = 10 },
                new ProductIngredient { ProductId = 3, IngredientId = 12 },
                new ProductIngredient { ProductId = 3, IngredientId = 15 });
        }

    }
}
