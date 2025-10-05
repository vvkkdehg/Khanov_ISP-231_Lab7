class Player
{
    private int health = 100;
    public void TakeDamage(int damage)
    {
        if (damage > 0)
        {
            health -= damage;
            Console.WriteLine($"Персонаж получил {damage} урона, осталось {health} здоровья");
        }
    }
    public int GetHealth()
    {
        return health;
    }
}
