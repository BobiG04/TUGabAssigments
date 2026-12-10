using System.Text;

namespace _8_3zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string text = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Sed metus est, dapibus ac eros nec, aliquam facilisis velit. Phasellus a aliquam nulla, eu pretium ipsum. Morbi rhoncus justo lobortis magna placerat luctus. Proin cursus libero risus, ut sollicitudin odio rhoncus quis. In ac nibh scelerisque, tincidunt nisi vitae, hendrerit felis. ";

            Console.WriteLine(text.TabulateIntervals());

            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            string city = "Враца";
            Console.WriteLine(city.TransliterateBgToEn());
        }
    }
}
