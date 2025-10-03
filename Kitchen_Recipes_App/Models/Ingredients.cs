using System.ComponentModel.DataAnnotations;

namespace Kitchen_Recipes_App.Models
{
    public class Ingredients
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string ingredientName { get; set; }

        public string? quantity { get; set; }

        public string? measurementUnit { get; set; }

        public int recipeId { get; set; }

        public Recipe? Recipe { get; set; }
    }
}
