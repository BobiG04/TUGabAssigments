namespace _11_1zad
{
    class Teacher
    {
        public int ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string DepartmentID { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public Teacher(int id, string firstName, string lastName, string departmentId)
        {
            ID = id;
            FirstName = firstName;
            LastName = lastName;
            DepartmentID = departmentId;
        }
    }
}