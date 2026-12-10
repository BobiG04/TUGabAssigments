using System;
using System.Collections.Generic;
using System.Text;

namespace _8_3zad
{
    public static class StringExtension
    {
        public static string TabulateIntervals(this string input)
        {
            if (!string.IsNullOrEmpty(input))
            {
                return input.Replace(' ', '\t');
            }
            return "The sting parameter is empty";
        }

        public static readonly Dictionary<char, string> BgToEnMap = new Dictionary<char, string>
        {
            // Uppercase (Главни букви)
        { 'А', "A" }, { 'Б', "B" }, { 'В', "V" }, { 'Г', "G" }, { 'Д', "D" },
        { 'Е', "E" }, { 'Ж', "Zh" }, { 'З', "Z" }, { 'И', "I" }, { 'Й', "Y" },
        { 'К', "K" }, { 'Л', "L" }, { 'М', "M" }, { 'Н', "N" }, { 'О', "O" },
        { 'П', "P" }, { 'Р', "R" }, { 'С', "S" }, { 'Т', "T" }, { 'У', "U" },
        { 'Ф', "F" }, { 'Х', "H" }, { 'Ц', "Ts" }, { 'Ч', "Ch" }, { 'Ш', "Sh" },
        { 'Щ', "Sht" }, { 'Ъ', "A" }, { 'Ь', "Y" }, { 'Ю', "Yu" }, { 'Я', "Ya" },

        // Lowercase (Малки букви)
        { 'а', "a" }, { 'б', "b" }, { 'в', "v" }, { 'г', "g" }, { 'д', "d" },
        { 'е', "e" }, { 'ж', "zh" }, { 'з', "z" }, { 'и', "i" }, { 'й', "y" },
        { 'к', "k" }, { 'л', "l" }, { 'м', "m" }, { 'н', "n" }, { 'о', "o" },
        { 'п', "p" }, { 'р', "r" }, { 'с', "s" }, { 'т', "t" }, { 'у', "u" },
        { 'ф', "f" }, { 'х', "h" }, { 'ц', "ts" }, { 'ч', "ch" }, { 'ш', "sh" },
        { 'щ', "sht" }, { 'ъ', "a" }, { 'ь', "y" }, { 'ю', "yu" }, { 'я', "ya" }
        };

        public static string TransliterateBgToEn(this string input)
        {
            StringBuilder result = new StringBuilder();

            foreach (char c in input)
            {
                char lower = char.ToLower(c);

                if (BgToEnMap.TryGetValue(lower, out var latin))
                {
                    if (char.IsUpper(c))
                        result.Append(char.ToUpper(latin[0]) + latin.Substring(1));
                    else
                        result.Append(latin);
                }
            }
            return result.ToString();
        }
    }
}
