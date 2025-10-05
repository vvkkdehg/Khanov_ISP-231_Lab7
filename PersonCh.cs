internal class PersonCh
{
    int age;
    public static int retirementAge = 65;
    public PersonCh(int age)
    {
        this.age = age;
    }
    public void CheckAge()
    {
        if (age >= retirementAge)
        {
            Console.WriteLine("Уже на пенсии");
        }
        else
            Console.WriteLine($"Сколько лет осталось до пенсии: {retirementAge - age}");
    }
}
