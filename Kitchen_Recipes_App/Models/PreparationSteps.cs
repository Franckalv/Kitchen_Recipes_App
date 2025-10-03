using System.ComponentModel.DataAnnotations;

namespace Kitchen_Recipes_App.Models
{
    public class PreparationSteps
    {
        [Key]
        public int id { get; set; }

        [Required]
        [MinLength(10)]
        public string stepDescription { get; set; }

        public int stepOrder { get; set; }

        public int recipeId { get; set; }

        public Recipe? Recipe { get; set; }
    }
}
