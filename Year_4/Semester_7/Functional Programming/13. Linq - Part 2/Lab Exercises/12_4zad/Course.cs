namespace _11_1zad
{
    class Course
    {
        public string Name { get; set; }
        public int TeacherID { get; set; }
        public string DepartmentID { get; set; }

        public Course(string name, int teacherId, string departmentId)
        {
            Name = name;
            TeacherID = teacherId;
            DepartmentID = departmentId;
        }
    }
}