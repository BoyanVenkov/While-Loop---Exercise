int cakeSideA = int.Parse(Console.ReadLine());
int cakeSideB = int.Parse(Console.ReadLine());

int cakePieces = cakeSideA * cakeSideB;

while (cakePieces > 0)
{
    string piecesTaken = Console.ReadLine();

    if (piecesTaken == "STOP")
    {
        Console.WriteLine($"{cakePieces} pieces are left.");
        return;
    }
    int piecesParsed = int.Parse(piecesTaken);
    cakePieces -= piecesParsed;
    if (cakePieces <= 0)
    {
        Console.WriteLine($"No more cake left! You need {Math.Abs(cakePieces)} pieces more.");
        return;
    }



}