namespace _11_1zad
{
    class Department
    {
        public string Name { get; set; }
        public int TeacherCount { get; set; }

        public Department(string name, int teacherCount)
        {
            Name = name;
            TeacherCount = teacherCount;
        }
    }
}