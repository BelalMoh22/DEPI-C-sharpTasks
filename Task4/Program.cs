namespace Task4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // First Student object
            Student student1 = new Student();
            student1.Id = 1;
            student1.Name = "Belal Mohamed";
            student1.Gender = "Male";
            student1.Email = "belal@gmail.com";
            student1.Phone = "01120303";
            student1.Address = "Cairo, Egypt";
            student1.CGPA = 3.8;

            student1.getInfo();
            Console.WriteLine("-----------------------------");
            // Second Student object
            Student student2 = new Student();
            student2.Id = 2;
            student2.Name = "Sara Ali";
            student2.Gender = "Female";
            student2.Email = "sara@gmail.com";
            student2.Phone = "01204599";
            student2.Address = "Alexandria, Egypt";
            student2.CGPA = 3.6;

            student2.getInfo();
        }
    }
}