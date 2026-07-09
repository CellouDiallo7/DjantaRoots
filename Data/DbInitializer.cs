using DjantaRoots.Models;

namespace DjantaRoots.Data;

public static class DbInitializer
{
    public static void Seed(ApplicationDbContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        context.Products.AddRange(
            new Product
            {
                Name = "Hibiscus Shampoo",
                Category = "Shampoing",
                Description = "Shampoing infusé à l'hibiscus et au miel pour un nettoyage en douceur.",
                Benefits = "Nettoie le cuir chevelu • Stimule la croissance • Apporte de la brillance",
                Ingredients = "Infused with Hibiscus & Honey",
                Weight = "8 OZ / 226 G",
                Price = 24.99m,
                ImageUrl = "/images/products/shampoo.jpeg",
                IsFeatured = true,
                IsActive = true
            },
            new Product
            {
                Name = "Hibiscus Ultra-Moisture Cream Leave-In",
                Category = "Crème hydratante",
                Description = "Crème leave-in ultra-hydratante qui scelle l'humidité au quotidien.",
                Benefits = "Fortifie • Scelle l'humidité • Restaure l'éclat",
                Ingredients = "Grape Seed Oil, Jojoba, Argan, Shea Butter, Aloe Vera",
                Weight = "8 OZ / 226 G",
                Price = 28.99m,
                ImageUrl = "/images/products/moisture-cream.jpeg",
                IsFeatured = true,
                IsActive = true
            },
            new Product
            {
                Name = "Hibiscus Hair Growth Oil",
                Category = "Huile de croissance",
                Description = "Huile botanique à l'hibiscus pour nourrir le cuir chevelu et favoriser la pousse.",
                Benefits = "Nourrit les racines • Stimule la croissance • Renforce les longueurs",
                Ingredients = "Hibiscus extract, Rosemary, Peppermint, Tea Tree oils",
                Weight = "4 OZ / 118 ML",
                Price = 22.99m,
                ImageUrl = "/images/products/collection.jpeg",
                IsFeatured = false,
                IsActive = true
            },
            new Product
            {
                Name = "Hibiscus Detangling Conditioner",
                Category = "Démêlant",
                Description = "Après-shampoing démêlant qui facilite le coiffage et adoucit les cheveux.",
                Benefits = "Démêle en douceur • Adoucit • Réduit la casse",
                Ingredients = "Hibiscus, Honey, Behentrimonium Methosulfate, Shea Butter",
                Weight = "8 OZ / 226 G",
                Price = 26.99m,
                ImageUrl = "/images/products/collection.jpeg",
                IsFeatured = false,
                IsActive = true
            },
            new Product
            {
                Name = "Hibiscus Scalp Treatment",
                Category = "Soins du cuir chevelu",
                Description = "Soin intensif pour le cuir chevelu, apaisant et revitalisant.",
                Benefits = "Apaise le cuir chevelu • Revitalise • Prépare à la croissance",
                Ingredients = "Hibiscus, Tea Tree, Rosemary, Aloe Vera",
                Weight = "6 OZ / 170 G",
                Price = 25.99m,
                ImageUrl = "/images/products/collection.jpeg",
                IsFeatured = false,
                IsActive = true
            });

        context.SaveChanges();
    }
}
