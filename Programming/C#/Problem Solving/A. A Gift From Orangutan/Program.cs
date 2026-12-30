
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    int min = arr.Min();
    int max = arr.Max();

    Console.WriteLine((max - min) * (n - 1));
}