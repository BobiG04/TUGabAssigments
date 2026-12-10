using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _11_2zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Console Code
            Console.OutputEncoding = Encoding.UTF8;
            #endregion

            Book[] books =
            {
                new Book("Иван Вазов","Под игото","Анубис", 2022),
                new Book("Иван Вазов","Нови страници","Просвета", 2025),
                new Book("Димитър Димов","Тютюн","Сиела", 2019),
                new Book("Елин Пелин","Гераците","Хермес", 2024),
                new Book("Йордан Йовков","Старопланински легенди","Захарий Стоянов", 2021),
                new Book("Дж. Р. Р. Толкин","Хобит","Бард", 1999),
            };

            #region 1
            string targetAuthor = "Иван Вазов";
            var queryByAuthor = books.Where(b => b.Author.Equals(targetAuthor, StringComparison.OrdinalIgnoreCase));
            Console.WriteLine($"Книги от автор {targetAuthor}:\n");
            foreach (var b in queryByAuthor) b.InfoDump();
            #endregion

            #region 2
            string titlePart = "легенди";
            var queryByTitlePart = from b in books
                                   where b.Title.IndexOf(titlePart, StringComparison.OrdinalIgnoreCase) >= 0
                                   select b;
            Console.WriteLine($"\nКниги със заглавие съдържащо \"{titlePart}\"");
            foreach (var b in queryByTitlePart) b.InfoDump();
            #endregion

            #region 3
            int currentYear = DateTime.Now.Year;
            var queryByLast5Years = books.Where(b => b.Year >= currentYear - 5);
            Console.WriteLine("\nИздадени през последните 5 години: \n");
            foreach (var b in queryByLast5Years) b.InfoDump();
            #endregion

            #region 4
            var queryByRecentAuthor = books.Where(b =>
                b.Author.Equals(targetAuthor, StringComparison.OrdinalIgnoreCase) &&
                b.Year >= currentYear - 2);
            Console.WriteLine($"\nНови книги през последните 2 години от {targetAuthor}");
            foreach (var b in queryByRecentAuthor) b.InfoDump();
            #endregion

            #region 5
            var queryOrderByAuthor = books.OrderBy(b => b.Author).ThenBy(b => b.Title);
            Console.WriteLine("\nПодредени по автор:\n");
            foreach (var b in queryOrderByAuthor) b.InfoDump();
            #endregion

            #region 6
            var queryOrderByTitle = from b in books
                                    orderby b.Title ascending
                                    select b;
            Console.WriteLine("\nПодредени по заглавие:\n");
            foreach (var b in queryOrderByTitle) b.InfoDump();
            #endregion

            #region 7
            var groupedByPublisher = from b in books
                                     group b by b.Publisher;

            Console.WriteLine("\nКниги, групирани по издателство\n");
            foreach (var group in groupedByPublisher)
            {
                Console.WriteLine($"Издателство: {group.Key}");
                foreach (var b in group) b.InfoDump();
            }
            #endregion

            #region 8
            var groupedAndSortedByAuthor = from b in books
                                           orderby b.Author ascending
                                           group b by b.Publisher;

            Console.WriteLine("\nГрупирани по издателство и подредени по автор\n");
            foreach (var group in groupedAndSortedByAuthor)
            {
                Console.WriteLine($"Издателство: {group.Key}");
                foreach (var b in group) b.InfoDump();
            }
            #endregion
        }
    }
}
