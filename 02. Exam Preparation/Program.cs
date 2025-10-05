double lowGrades = double.Parse(Console.ReadLine());
string solutionName = Console.ReadLine();
double grade = double.Parse(Console.ReadLine());

int lowGradeCount = 0;
int gradeCount = 1;
double gradeSum = grade;
string lastSolutionName = "";

if (grade <= 4)
{
    lowGradeCount++;
}

while (solutionName != "Enough")
{
    lastSolutionName = solutionName;
    solutionName = Console.ReadLine();
    if (solutionName == "Enough")
    {
        Console.WriteLine($"Average score: {gradeSum / gradeCount:f2}");
        Console.WriteLine($"Number of problems: {gradeCount}");
        Console.WriteLine($"Last problem: {lastSolutionName}");
        return;
    }
    grade = double.Parse(Console.ReadLine());
    gradeCount++;
    gradeSum += grade;

    if (grade <= 4)
    {
        lowGradeCount++;
        if (lowGradeCount == lowGrades)
        {
            Console.WriteLine($"You need a break, {lowGradeCount} poor grades.");
            return;
        }
    }
   
}
Console.WriteLine($"Average score: {gradeSum /gradeCount:f2}");
Console.WriteLine($"Number of problems: {gradeCount}");
Console.WriteLine($"Last problem: {solutionName}");