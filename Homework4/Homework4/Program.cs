namespace Homework4
{

    public class Person // სადაც აღიწერება ობიექტის სტრუქტურა

    {

        public string firstName;
        public string lastName;
        private int age;

        public Person(string name, string lastn, int ag)
        {
            firstName = name;
            lastName = lastn;
            if (ag > 0)
            {
                this.age = ag;
            }
        }
         public int getAge()
        {
            return this.age;
        }

        public void SayHello()
        {
            Console.WriteLine($"{firstName} {lastName} {age}");
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {

            Person p1 = new Person("lana", "zh", 20);
            Console.WriteLine( p1.getAge());

            Console.ReadKey();


            




        }
    }
}
