using System;

class Character
{
    protected int stamina;

    public Character(int startStamina)
    {
        stamina = startStamina;
    }

    public virtual void PerformAction(string action)
    {
        switch (action)
        {
            case "Run":
                stamina -= 10;
                break;

            case "Rest":
                stamina += 5;
                break;

            default:
                Console.WriteLine("Unknown action");
                break;
        }
    }
}

class Player : Character
{
    public Player(int startStamina) : base(startStamina) { }

    public void Simulate()
    {
        int turns = 0;

        while (stamina > 0 && turns < 3)
        {
            PerformAction("Run");
            Console.WriteLine("Player stamina: " + stamina);
            turns++;
        }
    }
}
