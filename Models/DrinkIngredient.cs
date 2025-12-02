namespace Cocktail.Models
{
    public class DrinkIngredient
    {
        public int DrinkId { get; set; }
        public Drink Drink { get; set; }

        public int IngredientId { get; set; }
        public Ingredient Ingredient { get; set; }

        public string Quantity { get; set; }
        public string Unit { get; set; } = "oz";

    }
}
