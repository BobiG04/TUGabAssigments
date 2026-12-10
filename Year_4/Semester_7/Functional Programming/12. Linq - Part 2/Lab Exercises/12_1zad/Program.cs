using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _11_1zad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Console_Code
            Console.OutputEncoding = Encoding.UTF8;
            #endregion

            List<Student> students = new List<Student>{
                new Student("Иван","Иванов","2205101","КСТ",4.50),
                new Student("Денислав","Петров","2207101","СКИ",5.34),
                new Student("Гергана","Колева","2207103","СКИ",4.34),
                new Student("Петя","Ивнаова","2205106","КСТ",5.04),
                new Student("Симона","Стойчева","2205111","КСТ",4.26),
                new Student("Тодор","Тодоров","2207121","СКИ",5.62),
            };

            int highScoreCount = students.Count(s => s.Scores > 5.00);
            Console.WriteLine($"Брой студенти с успех над 5.00: {highScoreCount}\n");

            var queryById = from s in students
                            orderby s.ID ascending
                            select s;

            Console.WriteLine("Подредени по ф. номер:\n");
            foreach (var s in queryById) s.InfoDump();

            var queryByName = students.OrderBy(s => s.Name).ThenBy(s => s.Family);

            Console.WriteLine("\nПодредени по име:\n");
            foreach (var s in queryByName) s.InfoDump();

            var queryByScores = from s in students
                                orderby s.Scores descending
                                select s;

            Console.WriteLine("\nПодредени по успех:\n");
            foreach (var s in queryByScores) s.InfoDump();

            var highScoreBySpeciality = from s in students
                                        where s.Scores >= 5.00
                                        group s by s.Speciality;

            Console.WriteLine("\nСтуденти с успех >= 5.00, групирани по специалност:\n");
            foreach (var group in highScoreBySpeciality)
            {
                Console.WriteLine($"Специалност: {group.Key}");
                foreach (var s in group) s.InfoDump();
            }

            var topGroups = from s in students
                            group s by s.Speciality into specGroup
                            where specGroup.Average(st => st.Scores) > 4.70
                            select specGroup;

            Console.WriteLine("\nСпециалности със среден успех над 4.70:\n");
            foreach (var group in topGroups)
            {
                Console.WriteLine($"Специалност: {group.Key} (Среден успех: {group.Average(s => s.Scores):F2})");
                foreach (var s in group) s.InfoDump();
            }
        }
    }
}
