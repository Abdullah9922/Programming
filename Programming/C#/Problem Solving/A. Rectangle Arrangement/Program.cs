
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());

    int maxA = 0;
    int maxB = 0;

    int w, h;
    while (n-- > 0)
    {
        string[] input = Console.ReadLine().Split();
        w = int.Parse(input[0]);
        h = int.Parse(input[1]);

        if(w > maxA ) maxA = w;
        if(h > maxB ) maxB = h;
    }

    Console.WriteLine(2 * (maxA + maxB));
}