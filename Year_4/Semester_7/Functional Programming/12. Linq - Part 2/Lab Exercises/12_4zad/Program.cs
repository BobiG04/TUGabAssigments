using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _11_1zad
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            var departments = new List<Department>
            {
                new Department("КСТ", 2),
                new Department("СКИ", 1)
            };

            var teachers = new List<Teacher>
            {
                new Teacher(1, "Иван", "Петров", "КСТ"),
                new Teacher(2, "Мария", "Георгиева", "КСТ"),
                new Teacher(3, "Георги", "Димитров", "СКИ")
            };

            var students = new List<Student>
            {
                new Student("Иван", "Иванов", "2205101", "КСТ", 4.50, "КСТ"),
                new Student("Петя", "Иванова", "2205106", "КСТ", 5.04, "КСТ"),
                new Student("Денислав", "Петров", "2207101", "СКИ", 5.34, "СКИ"),
                new Student("Тодор", "Тодоров", "2207121", "СКИ", 5.62, "СКИ")
            };

            var books = new List<Book>
            {
                new Book("Иван Петров", "Основи на C#", "ТУ Прес", 2024),
                new Book("Иван Петров", "Бази данни - ръководство", "ТУ Прес", 2025),
                new Book("Мария Георгиева", "Уеб технологии", "Сиела", 2023),
                new Book("Георги Димитров", "Компютърни мрежи", "Хермес", 2022)
            };

            var courses = new List<Course>
            {
                new Course("Програмиране на C#", 1, "КСТ"),
                new Course("Бази данни", 1, "КСТ"),
                new Course("Уеб дизайн", 2, "КСТ"),
                new Course("Компютърни мрежи", 3, "СКИ")
            };

            var teachersByDept = from d in departments
                                 join t in teachers on d.Name equals t.DepartmentID into deptTeachers
                                 select new { Department = d.Name, Teachers = deptTeachers };

            Console.WriteLine("1. Преподаватели по катедри\n");
            foreach (var item in teachersByDept)
            {
                Console.WriteLine($"Катедра {item.Department}:");
                foreach (var t in item.Teachers)
                    Console.WriteLine($"  - {t.FullName}");
            }

            string targetDept = "КСТ";
            var studentsInDept = from s in students
                                 join d in departments on s.DepartmentID equals d.Name
                                 where d.Name == targetDept
                                 select new { StudentName = $"{s.Name} {s.Family}", s.ID };

            Console.WriteLine($"\n2. Студенти в катедра {targetDept}\n");
            foreach (var s in studentsInDept)
                Console.WriteLine($"  - {s.StudentName} (ФН: {s.ID})");

            var booksByTeacher = from t in teachers
                                 join b in books on t.FullName equals b.Author into teacherBooks
                                 select new { Teacher = t.FullName, Books = teacherBooks };

            Console.WriteLine("\n3. Книги на всеки преподавател\n");
            foreach (var item in booksByTeacher)
            {
                Console.WriteLine($"Преподавател {item.Teacher}:");
                foreach (var b in item.Books)
                    Console.WriteLine($"  - \"{b.Title}\" ({b.Publisher}, {b.Year})");
            }

            int targetTeacherId = 1;
            var coursesByTeacher = from c in courses
                                   join t in teachers on c.TeacherID equals t.ID
                                   where t.ID == targetTeacherId
                                   select new { CourseName = c.Name, TeacherName = t.FullName };

            Console.WriteLine($"\n4. Курсове на преподавател с ID {targetTeacherId}\n");
            foreach (var c in coursesByTeacher)
                Console.WriteLine($"  - {c.CourseName} ({c.TeacherName})");

            var coursesByDept = from d in departments
                                join c in courses on d.Name equals c.DepartmentID into deptCourses
                                select new { Department = d.Name, Courses = deptCourses };

            Console.WriteLine("\n5. Курсове по катедри\n");
            foreach (var item in coursesByDept)
            {
                Console.WriteLine($"Катедра {item.Department}:");
                foreach (var c in item.Courses)
                    Console.WriteLine($"  - {c.Name}");
            }
        }
    }
}