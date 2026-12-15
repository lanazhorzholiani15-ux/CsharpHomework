using Homework1;
//TicketSystem.Run();
//BankSystem.Run();
Console.WriteLine("-----Calculator-------");
Console.Write("Enter First Number: ");
double firstNum = double.Parse(Console.ReadLine());

Console.Write("Enter Second Number: ");
double secondNum = double.Parse(Console.ReadLine());

double addition = firstNum + secondNum;
double sub = firstNum - secondNum;
double mult = firstNum * secondNum;
double div = firstNum / secondNum;

Console.WriteLine($"Addition: {addition}");
Console.WriteLine($"Subtraction: {sub}");
Console.WriteLine($"Multiplication: {mult}");
Console .WriteLine($"Division: {div}");

Console.WriteLine("-----EVEN ODD --------");
EvenOdd.Run();

Console.WriteLine("-----Adult Check --------");
AdultCheck.Run();


Console.WriteLine("-----LargestNumber --------");
LargestNumber.Run();

Console.WriteLine("-----Student Score --------");
StudentScore.Run();

Console.WriteLine("-----Sales System --------");
SalesSystem.Run();

Console.WriteLine("-----LogIN System --------");
LogInSystem.Run();

Console.WriteLine("-----WeekDays --------");
WeekDays.Run();

Console.WriteLine("-----tickets Systme --------");
TicketSystem.Run();

Console.WriteLine("-----Bank System --------");
BankSystem.Run();








