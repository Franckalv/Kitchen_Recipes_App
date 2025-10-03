using System.ComponentModel.DataAnnotations;

namespace Kitchen_Recipes_App.Models
{
    public class Recipe
    {
        [Key]
        public int id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string recipeName { get; set; }

        public string? description { get; set; }

        public int? preparationTime { get; set; }

        //ESTA PARTE ES LA RELACION DE UNO A MUCHOS CON INGREDIENTES Y PASOS DE PREPARACION
        public ICollection<Ingredients> Ingredients { get; set; } = new List<Ingredients>();
        public ICollection<PreparationSteps> PreparationSteps { get; set; } = new List<PreparationSteps>();
    }
}
