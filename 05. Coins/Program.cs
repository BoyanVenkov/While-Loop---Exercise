double change = double.Parse(Console.ReadLine());

int coinsCount = 0;
double changeValue = change;

while (changeValue > 0.001)
{
    if (changeValue >= 2)
    {
        coinsCount++;
        changeValue -= 2;
        if (changeValue < 0.01)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }
    if (changeValue < 2 & changeValue >= 1)
    {
        coinsCount++;
        changeValue -= 1;
        if (changeValue < 0.01)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }
    if (changeValue >= 0.50 & changeValue < 1)
    {
         coinsCount++;
        changeValue -= 0.50;
        if (changeValue < 0.01)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }
    if (changeValue < 0.50 & changeValue >= 0.20)
    {
        coinsCount++;
        changeValue -= 0.20;
        if (changeValue < 0.0001)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }
    if (changeValue >= 0.10 & changeValue < 0.20)
    {
        coinsCount++;
        changeValue -= 0.10;
        if (changeValue < 0.0001)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }
    if (changeValue < 0.10 & changeValue >= 0.05)
    {
        coinsCount++;
        changeValue -= 0.05;
        if (changeValue < 0.0001)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }
    if (changeValue < 0.05 & changeValue >= 0.02)
    {
        coinsCount++;
        changeValue -= 0.02;
        if (changeValue < 0.0001)
        {
            Console.WriteLine(coinsCount);
            return;
        }
    }
    if (changeValue < 0.02)
    {
        coinsCount++;
        changeValue -= 0.01;
        if (changeValue < 0.01)
        {
            Console.WriteLine(coinsCount);
            return;
        }
        changeValue = Math.Round(changeValue, 2);
    }

}