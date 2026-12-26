
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var a = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    int cnt0 = a.Sum();

    Console.WriteLine($"{cnt0 & 1} {Math.Min(cnt0, n * 2 - cnt0)}");
}
