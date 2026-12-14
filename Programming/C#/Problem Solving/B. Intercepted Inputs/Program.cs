int testcases = int.Parse(Console.ReadLine());

while (testcases-- > 0)
{
    int k = int.Parse(Console.ReadLine());

    int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    int[] freq = new int[k + 1];

    foreach (int x in arr)
    {
        freq[x]++;
    }

    int a = -1, b = -1;

    for (int i = 1; i <= k; i++)
    {
        if (i * i == k - 2)
        {
            if (freq[i] > 1)
            {
                a = i;
                b = i;
            }
        }
        else if ((k - 2) % i == 0)
        {
            if (freq[i] > 0 && freq[(k - 2) / i] > 0)
            {
                a = i;
                b = (k - 2) / i;
            }
        }
    }

    Console.WriteLine($"{a} {b}");
}