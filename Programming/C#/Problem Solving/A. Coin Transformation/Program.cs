
int tc = int.Parse(Console.ReadLine());

long n;
while (tc-- > 0)
{
    n = long.Parse(Console.ReadLine());
    long ans = 1;

    while (n > 3)
    {
        n /= 4;
        ans *= 2;
    }

    Console.WriteLine(ans);
}
