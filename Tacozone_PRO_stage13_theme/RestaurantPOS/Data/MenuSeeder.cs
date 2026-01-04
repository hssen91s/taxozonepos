using Microsoft.Data.Sqlite;

namespace RestaurantPOS.Data;

public static class MenuSeeder
{
    public static void SeedProducts(SqliteConnection con)
    {
        // Insert only if empty (first run)
        using (var check = con.CreateCommand())
        {
            check.CommandText = "SELECT COUNT(*) FROM products;";
            var count = (long)check.ExecuteScalar()!;
            if (count > 0) return;
        }

        // Helper to get category id
        long CatId(string cat)
        {
            using var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT id FROM categories WHERE name=$n;";
            cmd.Parameters.AddWithValue("$n", cat);
            return (long)(cmd.ExecuteScalar() ?? 0L);
        }

        void Add(string cat, int sort, string name, decimal price)
        {
            using var cmd = con.CreateCommand();
            cmd.CommandText = @"INSERT INTO products(category_id,name,price,is_active,sort_order)
                                VALUES ($cid,$name,$price,1,$sort);";
            cmd.Parameters.AddWithValue("$cid", CatId(cat));
            cmd.Parameters.AddWithValue("$name", name);
            cmd.Parameters.AddWithValue("$price", (double)price);
            cmd.Parameters.AddWithValue("$sort", sort);
            cmd.ExecuteNonQuery();
        }

        // TACOS (المينيو فيه أحجام M/L، هنا نخزن كل حجم كمنتج مستقل)
        Add("TACOS", 10, "Tacos Poulet (M)", 500);
        Add("TACOS", 11, "Tacos Poulet (L)", 750);
        Add("TACOS", 20, "Tacos Viande (M)", 550);
        Add("TACOS", 21, "Tacos Viande (L)", 800);
        Add("TACOS", 30, "Hot Tacos (M)", 500);
        Add("TACOS", 31, "Hot Tacos (L)", 750);
        Add("TACOS", 40, "Forest Tacos Poulet (M)", 600);
        Add("TACOS", 41, "Forest Tacos Poulet (L)", 850);
        Add("TACOS", 50, "Forest Tacos Viande (M)", 600);
        Add("TACOS", 51, "Forest Tacos Viande (L)", 850);
        Add("TACOS", 60, "Crispy Chicken Tacos (M)", 600);
        Add("TACOS", 61, "Crispy Chicken Tacos (L)", 850);
        Add("TACOS", 70, "Tacos Mixte (M)", 600);
        Add("TACOS", 71, "Tacos Mixte (L)", 850);
        Add("TACOS", 80, "Tacos Gratiné (Supplément)", 150);

        // BURRITO
        Add("BURRITO", 10, "Classic Burrito Poulet", 350);
        Add("BURRITO", 20, "Classic Burrito Viande", 400);
        Add("BURRITO", 30, "Hot Burrito", 350);
        Add("BURRITO", 40, "Pist Burrito", 400);
        Add("BURRITO", 50, "Bleu Burrito Poulet", 400);
        Add("BURRITO", 60, "Bleu Burrito Viande", 450);
        Add("BURRITO", 70, "Crispy Chicken Burrito", 500);
        Add("BURRITO", 80, "Fish Burrito", 550);

        // FAJITAS
        Add("FAJITAS", 10, "Fajitas Poulet", 350);
        Add("FAJITAS", 20, "Fajitas Viande", 400);
        Add("FAJITAS", 30, "Hot Fajitas", 350);
        Add("FAJITAS", 40, "Bleu Fajitas Poulet", 400);
        Add("FAJITAS", 50, "Bleu Fajitas Viande", 450);
        Add("FAJITAS", 60, "Forest Fajitas Poulet", 400);
        Add("FAJITAS", 70, "Forest Fajitas Viande", 450);

        // SANDWICH
        Add("SANDWICH", 10, "Sandwich Poulet", 280);
        Add("SANDWICH", 20, "Sandwich Viande", 350);
        Add("SANDWICH", 30, "Sandwich Mexicain", 300);
        Add("SANDWICH", 40, "Spécial Tacozone (Mixte, Gratiné, Pain maison)", 450);

        // BURGER
        Add("BURGER", 10, "Burger Algérien", 350);
        Add("BURGER", 20, "Burger Suprême", 400);
        Add("BURGER", 30, "Burger Crispy", 450);
        Add("BURGER", 40, "Burger Géant", 550);
        Add("BURGER", 50, "Tacozone Spécial", 600);

        // SUPPLEMENT / ACCOMPAGNEMENTS
        Add("SUPPLEMENT", 10, "Nachos", 400);
        Add("SUPPLEMENT", 20, "Barquette frite simple", 150);
        Add("SUPPLEMENT", 30, "Barquette frite épicée", 200);
        Add("SUPPLEMENT", 40, "Barquette frite fromage", 250);
        Add("SUPPLEMENT", 50, "Salade simple", 280);
        Add("SUPPLEMENT", 60, "Salade poulet", 400);
        Add("SUPPLEMENT", 70, "Salade thon", 450);
        Add("SUPPLEMENT", 80, "Gratin poulet", 600);
        Add("SUPPLEMENT", 90, "Gratin viande", 650);
        Add("SUPPLEMENT", 100, "Gratin 3 fromages", 550);
        Add("SUPPLEMENT", 110, "Gratin crispy", 650);

        // PIZZA
        Add("PIZZA", 10, "Pizza Margherita", 500);
        Add("PIZZA", 20, "Pizza Poulet", 650);
        Add("PIZZA", 30, "Pizza Viande", 700);
        Add("PIZZA", 40, "Pizza Thon", 600);
        Add("PIZZA", 50, "Pizza Végétarienne", 600);
        Add("PIZZA", 60, "Pizza Champignons", 650);
        Add("PIZZA", 70, "Pizza Épinards", 550);
        Add("PIZZA", 80, "Pizza Anchois", 700);
        Add("PIZZA", 90, "Pizza Hot", 650);
        Add("PIZZA", 100, "Pizza Fumée", 700);
        Add("PIZZA", 110, "Bleu Poulet", 850);
        Add("PIZZA", 120, "Bleu Viande", 950);
        Add("PIZZA", 130, "3 Fromages", 700);
        Add("PIZZA", 140, "4 Fromages", 800);
        Add("PIZZA", 150, "Chèvre Miel", 900);
        Add("PIZZA", 160, "Fruits de mer", 1000);
        Add("PIZZA", 170, "Saumon fumé", 1200);

        // BOISSONS
        Add("BOISSONS", 10, "Soda / Jus", 80);
        Add("BOISSONS", 20, "1L", 150);
        Add("BOISSONS", 30, "Canette", 100);
    }
}
