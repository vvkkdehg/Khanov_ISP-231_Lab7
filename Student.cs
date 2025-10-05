class Student
{
    public string name;
    public int age;
    public string group;

    public Student()
    {
        Console.WriteLine("Создание студента");
        name = "Неизвестно";
        age = 18;
        group = "Неизвестная";
    }

    public Student(string yourName)
    {
        name = yourName;
        age = 18;
        group = "Неизвестная";
    }

    public Student(string yourName, int yourAge)
    {
        name = yourName;
        age = yourAge;
        group = "Неизвестная";
    }

    public Student(string name, int age, string group)
    {
        this.name = name;
        this.age = age;
        this.group = group;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Имя - {name}, Возраст - {age}, Группа - {group}");
    }

    public bool IsAdult()
    {
        return age >= 18;
    }
}
