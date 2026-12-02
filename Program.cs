int[] input = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);

int x = input[0];
int y = input[1];
int n = input[2];

for (int i = 1; i <= n; i++)
{
    if (i % x == 0 && i % y == 0)
    {
        Console.WriteLine("FizzBuzz");
    }
    else if (i % x == 0)
    {
        Console.WriteLine("Fizz");

    }
    else if (i % y == 0)
    {
        Console.WriteLine("Buzz");
    }
    else
    {
        Console.WriteLine(i);
    }
}
    ;