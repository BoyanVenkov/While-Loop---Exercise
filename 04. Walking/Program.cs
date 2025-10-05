string steps = Console.ReadLine();
int GabbiesSteps = 0;

while (GabbiesSteps <= 10000)
{
    if (steps == "Going home")
    {
        int lastSteps = int.Parse(Console.ReadLine());
        GabbiesSteps += lastSteps;
        if (GabbiesSteps >= 10000)
        {
            Console.WriteLine($"Goal reached! Good job!");
            Console.WriteLine($"{GabbiesSteps - 10000} steps over the goal!");
            return;
        }
        Console.WriteLine($"{10000 - GabbiesSteps} more steps to reach goal.");
        return;
    }
    else
    {
        int parsnatiKrachki = int.Parse(steps);
        GabbiesSteps += parsnatiKrachki;
        if (GabbiesSteps >= 10000)
        {
            Console.WriteLine($"Goal reached! Good job!");
            Console.WriteLine($"{GabbiesSteps - 10000} steps over the goal!");
            return;
        }
    }
        steps = Console.ReadLine();
}