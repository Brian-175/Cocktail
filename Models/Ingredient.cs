using System.Text.Json.Serialization;


namespace Cocktail.Models
{
    public class Ingredient
    {
        public int IngredientId { get; set; }
        public string Name { get; set; }

        [JsonIgnore]
        public ICollection<DrinkIngredient> DrinkIngredients { get; set; }
            = new List<DrinkIngredient>();


       
    }
}
