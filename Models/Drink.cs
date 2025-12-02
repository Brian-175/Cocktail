namespace Cocktail.Models
{
    public class Drink
    {
        public int DrinkId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Recipe { get; set; }


        public ICollection<DrinkIngredient> DrinkIngredients { get; set; }
            = new List<DrinkIngredient>();
    }
}
