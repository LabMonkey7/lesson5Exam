

Console.WriteLine("Please enter a positive number: ");
int n = int.Parse(Console.ReadLine());

while(n <= 0)
{
	Console.WriteLine($"The number {n} is not great than 0, Please enter a new number: ");
    n = int.Parse(Console.ReadLine());
}
Console.WriteLine($"The number {n} is greater than 0.");
