using Cocktail.Models;
using Microsoft.EntityFrameworkCore;
namespace Cocktail.Data
{
    public class CocktailContext : DbContext
    {
        public DbSet<Drink> Drinks { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<DrinkIngredient> DrinkIngredients { get; set; }

        public CocktailContext(DbContextOptions<CocktailContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //join table
            modelBuilder.Entity<DrinkIngredient>()
                .HasKey(di => new { di.DrinkId, di.IngredientId });

            modelBuilder.Entity<DrinkIngredient>()
                .HasOne(di => di.Drink)
                .WithMany(d => d.DrinkIngredients)
                .HasForeignKey(di => di.DrinkId);

            modelBuilder.Entity<DrinkIngredient>()
                .HasOne(di => di.Ingredient)
                .WithMany(i => i.DrinkIngredients)
                .HasForeignKey(di => di.IngredientId);

            modelBuilder.Entity<Ingredient>().HasData(
                new Ingredient { IngredientId = 1, Name = "Vodka" },
                new Ingredient { IngredientId = 2, Name = "Gin" },
                new Ingredient { IngredientId = 3, Name = "Rum" },
                new Ingredient { IngredientId = 4, Name = "Tequila" },
                new Ingredient { IngredientId = 5, Name = "Triple Sec" },
                new Ingredient { IngredientId = 6, Name = "Lime Juice" },
                new Ingredient { IngredientId = 7, Name = "Lemon Juice" },
                new Ingredient { IngredientId = 8, Name = "Simple Syrup" },
                new Ingredient { IngredientId = 9, Name = "Cranberry Juice" },
                new Ingredient { IngredientId = 10, Name = "Cola" },
                new Ingredient { IngredientId = 11, Name = "Orange Juice" },
                new Ingredient { IngredientId = 12, Name = "Soda Water" },
                new Ingredient { IngredientId = 13, Name = "Mint Leaves" },
                new Ingredient { IngredientId = 14, Name = "Angostura Bitters" },
                new Ingredient { IngredientId = 15, Name = "Coffee Liqueur" },
                new Ingredient { IngredientId = 16, Name = "Cream" },
                new Ingredient { IngredientId = 17, Name = "Campari" },
                new Ingredient { IngredientId = 18, Name = "Sweet Vermouth" },
                new Ingredient { IngredientId = 19, Name = "Tomato Juice"},
                new Ingredient { IngredientId = 20, Name = "Ginger Beer" },
                new Ingredient { IngredientId = 21, Name = "Whiskey" },
                new Ingredient { IngredientId = 22, Name = "Champagne"},
                new Ingredient { IngredientId = 23, Name = "Coconut Cream"},
                new Ingredient { IngredientId = 24, Name = "Pineapple Juice"},
                new Ingredient { IngredientId = 25, Name = "Tonic Water"},
                new Ingredient { IngredientId = 26, Name = "Worchester Sauce"}
                );

            modelBuilder.Entity<Drink>().HasData(
               new Drink { DrinkId = 1, Name = "Margarita", Description = "Classic tequila cocktail", Recipe = "Shake and strain over ice" },
               new Drink { DrinkId = 2, Name = "Cosmopolitan", Description = "Vodka cocktail with cranberry", Recipe = "Shake with ice and strain" },
               new Drink { DrinkId = 3, Name = "Mojito", Description = "Rum cocktail with mint", Recipe = "Muddle mint and mix with rum" },
               new Drink { DrinkId = 4, Name = "Old Fashioned", Description = "Classic whiskey cocktail", Recipe = "Stir with sugar syrup and bitters. Garnish with orange peel." },
               new Drink { DrinkId = 5, Name = "Martini", Description = "Gin or vodka cocktail", Recipe = "Stir or shake with vermouth" },
               new Drink { DrinkId = 6, Name = "Whiskey Sour", Description = "Whiskey with lemon juice", Recipe = "Shake and strain over ice" },
               new Drink { DrinkId = 7, Name = "Daiquiri", Description = "Rum with lime juice", Recipe = "Shake with ice and strain" },
               new Drink { DrinkId = 8, Name = "Negroni", Description = "Gin, Campari, Vermouth", Recipe = "Stir with ice and strain" },
               new Drink { DrinkId = 9, Name = "Tequila Sunrise", Description = "Tequila with orange juice and grenadine", Recipe = "Build in glass over ice" },
               new Drink { DrinkId = 10, Name = "Long Island Iced Tea", Description = "Mixed spirits with cola", Recipe = "Shake and top with cola" },
               new Drink { DrinkId = 11, Name = "Pina Colada", Description = "Rum cocktail with coconut and pineapple", Recipe = "Blend with ice" },
               new Drink { DrinkId = 12, Name = "Gin and Tonic", Description = "Simple gin cocktail", Recipe = "Build over ice with tonic water" },
               new Drink { DrinkId = 13, Name = "Bloody Mary", Description = "Vodka with tomato juice", Recipe = "Stir with ice and spices" },
               new Drink { DrinkId = 14, Name = "Mai Tai", Description = "Rum-based tropical cocktail", Recipe = "Shake with ice and strain" },
               new Drink { DrinkId = 15, Name = "Moscow Mule", Description = "Vodka with ginger beer", Recipe = "Build over ice in copper mug" },
               new Drink { DrinkId = 16, Name = "Tom Collins", Description = "Gin cocktail with lemon juice", Recipe = "Shake and top with soda" },
               new Drink { DrinkId = 17, Name = "Espresso Martini", Description = "Coffee liqueur and vodka", Recipe = "Shake with ice and strain" },
               new Drink { DrinkId = 18, Name = "Cuba Libre", Description = "Rum with cola and lime", Recipe = "Build over ice" },
               new Drink { DrinkId = 19, Name = "French 75", Description = "Gin and champagne cocktail", Recipe = "Shake and top with champagne" },
               new Drink { DrinkId = 20, Name = "Sidecar", Description = "Cognac with triple sec", Recipe = "Shake with ice and strain" }
               );

            modelBuilder.Entity<DrinkIngredient>().HasData(
               // Margarita
               new DrinkIngredient { DrinkId = 1, IngredientId = 4, Quantity = "2" }, // Tequila
               new DrinkIngredient { DrinkId = 1, IngredientId = 6, Quantity = "1" }, // Lime Juice
               new DrinkIngredient { DrinkId = 1, IngredientId = 5, Quantity = "1" }, // Triple Sec

               // Cosmopolitan
               new DrinkIngredient { DrinkId = 2, IngredientId = 1, Quantity = "2" }, // Vodka
               new DrinkIngredient { DrinkId = 2, IngredientId = 9, Quantity = "1" }, // Cranberry Juice
               new DrinkIngredient { DrinkId = 2, IngredientId = 5, Quantity = "1/2" }, // Triple Sec
               new DrinkIngredient { DrinkId = 2, IngredientId = 6, Quantity = "1/2" }, // Lime Juice

               // Mojito
               new DrinkIngredient { DrinkId = 3, IngredientId = 3, Quantity = "2" }, // Rum
               new DrinkIngredient { DrinkId = 3, IngredientId = 6, Quantity = "1" }, // Lime Juice
               new DrinkIngredient { DrinkId = 3, IngredientId = 13, Quantity = "6", Unit = " Leaves" }, // Mint Leaves
               new DrinkIngredient { DrinkId = 3, IngredientId = 8, Quantity = "1/2" }, // Simple Syrup

               // Old Fashioned
               new DrinkIngredient { DrinkId = 4, IngredientId = 21, Quantity = "3"}, // Whiskey
               new DrinkIngredient { DrinkId = 4, IngredientId = 8, Quantity = "1/2" },  // Simple Syrup
               new DrinkIngredient { DrinkId = 4, IngredientId = 14, Quantity = "2", Unit = "Drops" }, // Bitters

               // Martini
               new DrinkIngredient { DrinkId = 5, IngredientId = 2, Quantity = "2" }, // Gin
               new DrinkIngredient { DrinkId = 5, IngredientId = 18, Quantity = "1" }, // Sweet Vermouth

               // Whiskey Sour
               new DrinkIngredient { DrinkId = 6, IngredientId = 21, Quantity = "2" }, // Whiskey
               new DrinkIngredient { DrinkId = 6, IngredientId = 7, Quantity = "1" }, // Lemon Juice
               new DrinkIngredient { DrinkId = 6, IngredientId = 8, Quantity = "1/2" }, // Simple Syrup

               // Daiquiri
               new DrinkIngredient { DrinkId = 7, IngredientId = 3, Quantity = "2" }, // Rum
               new DrinkIngredient { DrinkId = 7, IngredientId = 6, Quantity = "1" }, // Lime Juice
               new DrinkIngredient { DrinkId = 7, IngredientId = 8, Quantity = "1/2" }, // Simple Syrup

               // Negroni
               new DrinkIngredient { DrinkId = 8, IngredientId = 2, Quantity = "1" }, // Gin
               new DrinkIngredient { DrinkId = 8, IngredientId = 17, Quantity = "1" }, // Campari
               new DrinkIngredient { DrinkId = 8, IngredientId = 18, Quantity = "1" }, // Sweet Vermouth

               // Tequila Sunrise
               new DrinkIngredient { DrinkId = 9, IngredientId = 4, Quantity = "2" }, // Tequila
               new DrinkIngredient { DrinkId = 9, IngredientId = 11, Quantity = "4" }, // Orange Juice

               // Long Island Iced Tea
               new DrinkIngredient { DrinkId = 10, IngredientId = 1, Quantity = "1/2" }, // Vodka
               new DrinkIngredient { DrinkId = 10, IngredientId = 2, Quantity = "1/2" }, // Gin
               new DrinkIngredient { DrinkId = 10, IngredientId = 3, Quantity = "1/2" }, // Rum
               new DrinkIngredient { DrinkId = 10, IngredientId = 4, Quantity = "1/2" }, // Tequila
               new DrinkIngredient { DrinkId = 10, IngredientId = 5, Quantity = "1/2" }, // Triple Sec
               new DrinkIngredient { DrinkId = 10, IngredientId = 10, Quantity = "1" }, // Cola

               // Pina Colada
               new DrinkIngredient { DrinkId = 11, IngredientId = 3, Quantity = "2" },   // Rum
               new DrinkIngredient { DrinkId = 11, IngredientId = 23, Quantity = "1 1/2" }, // Coconut Cream
               new DrinkIngredient { DrinkId = 11, IngredientId = 24, Quantity = "3" },   // Pineapple Juice

               // Gin and Tonic
               new DrinkIngredient { DrinkId = 12, IngredientId = 2, Quantity = "2" },   // Gin
               new DrinkIngredient { DrinkId = 12, IngredientId = 25, Quantity = "4" },  // Tonic Water

               // Bloody Mary
               new DrinkIngredient { DrinkId = 13, IngredientId = 1, Quantity = "2" },   // Vodka
               new DrinkIngredient { DrinkId = 13, IngredientId = 19, Quantity = "6" },  // Tomato Juice
               new DrinkIngredient { DrinkId = 13, IngredientId = 26, Quantity = "1/2" },  // Worchester
               

               // Mai Tai
               new DrinkIngredient { DrinkId = 14, IngredientId = 3, Quantity = "2" },   // Rum
               new DrinkIngredient { DrinkId = 14, IngredientId = 5, Quantity = "1/2" }, // Triple Sec
               new DrinkIngredient { DrinkId = 14, IngredientId = 6, Quantity = "1" },   // Lime Juice
               new DrinkIngredient { DrinkId = 14, IngredientId = 8, Quantity = "1/2" }, // Simple Syrup

               // Moscow Mule
               new DrinkIngredient { DrinkId = 15, IngredientId = 1, Quantity = "2" },   // Vodka
               new DrinkIngredient { DrinkId = 15, IngredientId = 20, Quantity = "4" },  //Ginger Beer
               new DrinkIngredient { DrinkId = 15, IngredientId = 6, Quantity = "1/2" }, // Lime Juice

               // Tom Collins
               new DrinkIngredient { DrinkId = 16, IngredientId = 2, Quantity = "2" },   // Gin
               new DrinkIngredient { DrinkId = 16, IngredientId = 7, Quantity = "1" },   // Lemon Juice
               new DrinkIngredient { DrinkId = 16, IngredientId = 12, Quantity = "4" },  // Soda Water
               new DrinkIngredient { DrinkId = 16, IngredientId = 8, Quantity = "1/2" }, // Simple Syrup

               // Espresso Martini
               new DrinkIngredient { DrinkId = 17, IngredientId = 1, Quantity = "2" },   // Vodka
               new DrinkIngredient { DrinkId = 17, IngredientId = 15, Quantity = "1" },  // Coffee Liqueur
               new DrinkIngredient { DrinkId = 17, IngredientId = 16, Quantity = "1" },  // Cream

               // Cuba Libre
               new DrinkIngredient { DrinkId = 18, IngredientId = 3, Quantity = "2" },   // Rum
               new DrinkIngredient { DrinkId = 18, IngredientId = 10, Quantity = "4" },  // Cola
               new DrinkIngredient { DrinkId = 18, IngredientId = 6, Quantity = "1/2" }, // Lime Juice

               // French 75
               new DrinkIngredient { DrinkId = 19, IngredientId = 2, Quantity = "1 1/2" }, // Gin
               new DrinkIngredient { DrinkId = 19, IngredientId = 7, Quantity = "3/4" },// Lemon Juice
               new DrinkIngredient { DrinkId = 19, IngredientId = 8, Quantity = "1/2" }, // Simple Syrup
               new DrinkIngredient { DrinkId = 19, IngredientId = 22, Quantity = "4"},                                                                          // Champagne not included in ingredient table; you can add a new IngredientId if desired

               // Sidecar
               new DrinkIngredient { DrinkId = 20, IngredientId = 18, Quantity = "2" },  // Sweet Vermouth (or Cognac if added)
               new DrinkIngredient { DrinkId = 20, IngredientId = 5, Quantity = "1" },   // Triple Sec
               new DrinkIngredient { DrinkId = 20, IngredientId = 7, Quantity = "3/4" } // Lemon Juice
               );


        }
    }
}
