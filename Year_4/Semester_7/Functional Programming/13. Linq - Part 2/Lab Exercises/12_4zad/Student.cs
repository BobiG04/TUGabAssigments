using System;
using System.Collections.Generic;
using System.Text;

namespace _11_1zad
{
    internal class Student
    {
        public string Name { get; set; }
        public string Family { get; set; }
        public string ID { get; set; }
        public string Speciality { get; set; }
        public double Scores { get; set; }
        public string DepartmentID {get;set;}

        public Student(string name, string family, string id, string speciality, double scores, string departmentId)
        {
            Name = name;
            Family = family;
            ID = id;
            Speciality = speciality;
            Scores = scores;
            DepartmentID = departmentId;
        }

        public void InfoDump()
        {
            Console.WriteLine(  $"{ID} | {Name} {Family} | {Speciality} | Успех: {Scores:F2}");
        }
    }
}
