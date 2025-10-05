double cashNeeded = double.Parse(Console.ReadLine());
double currentCash = double.Parse(Console.ReadLine());
int days = 0;
int daysSpend = 0;


while (cashNeeded > currentCash)
{
    string action = Console.ReadLine();
    double sum = double.Parse(Console.ReadLine());
    days++;
    if (action == "save")
    {
        currentCash += sum;
        daysSpend = 0;
        if (currentCash >= cashNeeded)
            {
            Console.WriteLine($"You saved the money for {days} days.");
            return;
            }
    }
    else if (action == "spend")
    {
        currentCash -= sum;
        daysSpend++;
        if (currentCash<=0)
        {
            currentCash = 0;
        }
        if (daysSpend >= 5)
        {
            Console.WriteLine($"You can't save the money.");
            Console.WriteLine($"{days}");
            return;
        }
    }
}