int sideA = int.Parse(Console.ReadLine());
int sideB = int.Parse(Console.ReadLine());
int height = int.Parse(Console.ReadLine());

int space = sideA * sideB * height;

while (space > 0)
{
    string boxesMoved = Console.ReadLine();
    if (boxesMoved == "Done")
    {
        Console.WriteLine($"{space} Cubic meters left.");
        return;
    }
    int boxesParsed = int.Parse(boxesMoved);
    space -= boxesParsed;
    if (space <=0)
    {
        Console.WriteLine($"No more free space! You need {Math.Abs(space)} Cubic meters more.");
        return;
    }
}