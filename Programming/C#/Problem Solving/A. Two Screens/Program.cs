
int tc = int.Parse(Console.ReadLine());

string s, t;
while (tc-- > 0)
{
    s = Console.ReadLine();
    t = Console.ReadLine();

    int lcp = 0;
    int n = s.Length;
    int m = t.Length;

    for (int i = 1; i <= Math.Min(n, m); i++)
    {
        if (s.Substring(0, i) == t.Substring(0, i))
        {
            lcp = i;
        }
    }

    Console.WriteLine(n + m - Math.Max(lcp, 1) + 1);
}