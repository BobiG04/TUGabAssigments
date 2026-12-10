namespace _11_2zad
{
    internal class Book
    {
        public string Author { get; set; }
        public string Title { get; set; }
        public string Publisher { get; set; }
        public int Year { get; set; }

        public Book() {}
        public Book(string author, string title, string publisher, int year)
        {
            Author = author;
            Title = title;
            Publisher = publisher;
            Year = year;
        }

        public void InputBook()
        {
            Console.Write("Автор:");
            Author = Console.ReadLine();
            Console.Write("Заглавие:");
            Title = Console.ReadLine();
            Console.Write("Издателство:");
            Publisher = Console.ReadLine();
            Console.Write("Година на издаване:");
            Year = int.Parse(Console.ReadLine());
        }

        public void InfoDump()
        {
            Console.WriteLine($"\"{Title}\" - {Author} ({Publisher}, {Year})");
        }
    }
}
