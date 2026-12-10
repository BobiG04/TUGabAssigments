namespace _5_1zad
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Console.Write("Enter the number of students: ");
            int n = int.Parse(Console.ReadLine());
            (int, string, int)[] studentData = new (int,string,int)[n];

            for (int i = 0; i < studentData.Length; i++)
            {
                studentData[i] = AddStudent(i + 1);
            }

            foreach (var student in studentData) {

                Console.WriteLine(ShowStudentData(student));

            }
        }

        static (int, string, int) AddStudent (int numberInList)
        {
            Console.WriteLine($"Enter the name of the sudent {numberInList}:");
            string name = Console.ReadLine();
            Console.WriteLine($"Enter the mark of the sudent {numberInList}:");
            int mark = int.Parse((Console.ReadLine()));

            return (numberInList, name, mark);
        }

        static string ShowStudentData((int, string, int) studentDataArg)
        {
            return studentDataArg.Item1.ToString() + " " + studentDataArg.Item2 + " " + studentDataArg.Item3.ToString();
        }
    }
}
