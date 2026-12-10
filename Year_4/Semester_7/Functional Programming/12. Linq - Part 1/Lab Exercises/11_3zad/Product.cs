using System;
using System.Collections.Generic;
using System.Text;

namespace _11_3zad
{
    internal class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int Quantity { get; set; }

        public Product(string name, string category, decimal price, DateTime expirationDate, int quantity) {

            Name = name;
            Category = category;
            Price = price;
            ExpirationDate = expirationDate;
            Quantity = quantity;
        }

        public void InfoDump()
        {
            Console.WriteLine($"{Name} [{Category}] | Цена: {Price:F2} евро | Годен до: {ExpirationDate:DD.MM.YYYY} | Наличност: {Quantity} бр.");
        }
    }
}
