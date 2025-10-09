using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kitchen_Recipes_App.Models
{
    public class AppDbContext : IdentityDbContext<Usuario>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Ingredients> Ingredients { get; set; }
        public DbSet<PreparationSteps> PreparationSteps { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Recipe>().HasData(
                new Recipe
                {
                    id = 1,
                    recipeName = "Ensalada César",
                    description = "Ensalada clásica con pollo, lechuga y aderezo césar",
                    preparationTime = 20
                },
                new Recipe
                {
                    id = 2,
                    recipeName = "Pasta Carbonara",
                    description = "Pasta con salsa de crema, huevo y queso parmesano",
                    preparationTime = 30
                },
                new Recipe
                {
                    id = 3,
                    recipeName = "Sopa de tomate",
                    description = "Sopa ligera de tomate con albahaca",
                    preparationTime = 40
                }
                );

            modelBuilder.Entity<Ingredients>().HasData(
                new Ingredients
                {
                    id = 1,
                    ingredientName = "Lechuga romana",
                    quantity = "1",
                    measurementUnit = "Unidad",
                    recipeId = 1
                },
                new Ingredients
                {
                    id = 2,
                    ingredientName = "Pollo a la parrilla",
                    quantity = "200",
                    measurementUnit = "Gramos",
                    recipeId = 1
                },
                new Ingredients
                {
                    id = 3,
                    ingredientName = "Aderezo César",
                    quantity = "50",
                    measurementUnit = "Mililitros",
                    recipeId = 1
                }
                );
            modelBuilder.Entity<PreparationSteps>().HasData(
                new PreparationSteps {
                    id = 1,
                    stepDescription = "Lavar la lechuga romana y cortarla en trozos",
                    stepOrder = 1,
                    recipeId = 1
                },
                new PreparationSteps
                {
                    id = 2,
                    stepDescription = "Asar el pollo a la parrilla y cortarlo en tiras",
                    stepOrder = 2,
                    recipeId = 1
                },
                new PreparationSteps
                {
                    id = 3,
                    stepDescription = "Mezclar la lechuga, el pollo y el aderezo césar",
                    stepOrder = 3,
                    recipeId = 1
                }
                );

            modelBuilder.Entity<Ingredients>().HasData(
                new Ingredients
                {
                    id = 4,
                    ingredientName = "Pasta espagueti",
                    quantity = "250",
                    measurementUnit = "Gramos",
                    recipeId = 2
                },
                new Ingredients
                {
                    id = 5,
                    ingredientName = "Crema de leche",
                    quantity = "100",
                    measurementUnit = "Mililitros",
                    recipeId = 2
                },
                new Ingredients
                {
                    id = 6,
                    ingredientName = "Huevo",
                    quantity = "1",
                    measurementUnit = "Unidad",
                    recipeId = 2
                },
                new Ingredients
                {
                    id = 7,
                    ingredientName = "Queso parmesano",
                    quantity = "50",
                    measurementUnit = "Gramos",
                    recipeId = 2
                }
                );

            modelBuilder.Entity<PreparationSteps>().HasData(
                new PreparationSteps
                {
                    id = 4,
                    stepDescription = "Cocer la pasta en agua hirviendo con sal.",
                    stepOrder = 1,
                    recipeId = 2
                },
                new PreparationSteps
                {
                    id = 5,
                    stepDescription = "Mezclar el huevo, la crema y el queso parmesano",
                    stepOrder = 2,
                    recipeId = 2
                },
                new PreparationSteps
                {
                    id = 6,
                    stepDescription = "Añadir la mezcla a la pasta caliente",
                    stepOrder = 3,
                    recipeId = 2
                }
                );

            modelBuilder.Entity<Ingredients>().HasData(
                new Ingredients
                {
                    id = 8,
                    ingredientName = "Tomates frescos",
                    quantity = "500",
                    measurementUnit = "Gramos",
                    recipeId = 3
                },
                new Ingredients
                {
                    id = 9,
                    ingredientName = "Albahaca",
                    quantity = "5",
                    measurementUnit = "Hojas",
                    recipeId = 3
                }
                );

            modelBuilder.Entity<PreparationSteps>().HasData(
                new PreparationSteps
                {
                    id = 7,
                    stepDescription = "Cortar los tomates y hervirlos hasta que se ablanden",
                    stepOrder = 1,
                    recipeId = 3
                },
                new PreparationSteps
                {
                    id = 8,
                    stepDescription = "Licuar los tomates y agregar albahaca",
                    stepOrder = 2,
                    recipeId = 3
                },
                new PreparationSteps
                {
                    id = 9,
                    stepDescription = "Cocinar por 10 minutos y servir caliente",
                    stepOrder = 3,
                    recipeId = 3
                }
                );
        }
    }
}
