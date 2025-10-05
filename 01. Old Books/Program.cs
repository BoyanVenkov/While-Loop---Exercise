string favBook = Console.ReadLine();

string browsedBook = Console.ReadLine();

int bookCount = 0;

while (browsedBook != favBook)
{
    if (browsedBook == favBook)
    {
        Console.WriteLine($"You checked {bookCount} books and found it.");
        return;
    }
    if (browsedBook == "No More Books")
    {
        Console.WriteLine($"The book you search is not here!");
        Console.WriteLine($"You checked {bookCount} books.");
        return;
    }


    browsedBook = Console.ReadLine();
    bookCount++;
}
Console.WriteLine($"You checked {bookCount} books and found it.");