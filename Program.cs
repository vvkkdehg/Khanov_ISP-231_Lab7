using System.Runtime.InteropServices;

namespace Khanov_ISP_231_Lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Student student = new Student();
            //Student student2 = new Student();
            //student.name = "Влад";
            //student.age = 18;
            //student.group = "ISP-231";
            //student.PrintInfo();

            //student2.name = "Женя";
            //student2.age = 17;
            //student2.group = "ISP-231";
            //student2.PrintInfo();

            //Console.WriteLine($"{student.name} совершеннолетний - {student.IsAdult()}");

            //Car car = new Car();
            //car.model = "Audi";
            //car.Accelerate(80);

            //Player player1 = new Player();
            //Console.WriteLine(player1.GetHealth());
            //player1.TakeDamage(55);
            //Console.WriteLine(player1.GetHealth());

            //Television tv = new Television();
            //tv.SetVolume(78);
            //tv.SetVolume(145);

            //Student student3 = new Student();
            //student3.PrintInfo();
            //Student student4 = new Student("Денис");
            //Student student5 = new Student("Тимофей", 24);
            //Student student6 = new Student("Лариса", 24, "ISP-231");

            //Person.Print();
            //Console.WriteLine();

            BankAccount bankAccount = new BankAccount();
            bankAccount.Deposit(50);
            bankAccount.Withdraw(23);

            PersonCh bob = new(68);
            bob.CheckAge();
            PersonCh tom = new(37);
            tom.CheckAge();
            Console.WriteLine(PersonCh.retirementAge);
            PersonCh.retirementAge = 67;

        }
        class Person
        {
            static public void Print()
            {
                Console.WriteLine("Hello");
            }
        }
    }
}
