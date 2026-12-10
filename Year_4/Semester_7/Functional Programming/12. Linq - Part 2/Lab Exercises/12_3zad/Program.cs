using System.Text;

namespace _11_3zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Console Code
            Console.OutputEncoding = Encoding.UTF8;
            #endregion

            List<Product> products = new List<Product>();
            products.Add(new Product("Минерална вода", "напитка", 1.20m, new DateTime(2027, 6, 15), 50));
            products.Add(new Product("Баничка със сирене", "храна", 2.50m, new DateTime(2026, 12, 4), 12));
            products.Add(new Product("Студен чай с праскова", "напитка", 2.10m, new DateTime(2027, 3, 10), 25));
            products.Add(new Product("Кроасан с шоколад", "храна", 1.80m, new DateTime(2026, 12, 6), 18));
            products.Add(new Product("Айрян", "напитка", 1.50m, new DateTime(2027, 12, 5), 15));

            #region 1
            string searchName = "Айрян";
            var queryFoundProducts = products.Where(p => p.Name.Equals(searchName, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Търсене за продукт: {searchName}\n");
            foreach (var p in queryFoundProducts) p.InfoDump();
            #endregion

            #region 2
            var querySortedDrinks = from p in products
                                    where p.Category.Equals("напитка", StringComparison.OrdinalIgnoreCase)
                                    orderby p.Name ascending
                                    select p;
            Console.WriteLine("\nНапитки\n");
            foreach (var p in querySortedDrinks) p.InfoDump();
            #endregion

            #region 3
            var byExpiry = products.OrderBy(p => p.ExpirationDate);
            Console.WriteLine("\nВсички продукти по срок на годност\n");
            foreach (var p in byExpiry) p.InfoDump();
            #endregion

            #region 4
            DateTime deadline = new DateTime(2026, 12, 6);
            var expiringSoon = products.Where(p => p.ExpirationDate <= deadline);
            Console.WriteLine($"\nПродукти с изтичащ срок до {deadline:dd.MM.yyyy}\n");
            foreach (var p in expiringSoon) p.InfoDump();
            #endregion

            #region 5
            var groupedByCategory = from p in products
                                    orderby p.Name ascending
                                    group p by p.Category;

            Console.WriteLine("\nПродукти, групирани по вид и подредени по име\n");
            foreach (var group in groupedByCategory)
            {
                Console.WriteLine($"Категория: {group.Key}");
                foreach (var p in group) p.InfoDump();
            }
            #endregion
        }
    }
}
