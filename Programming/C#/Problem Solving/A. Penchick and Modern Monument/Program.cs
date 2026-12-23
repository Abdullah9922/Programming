
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    Dictionary<int, int> freq = new Dictionary<int, int>();

    foreach (int x in arr)
    {
        if (freq.ContainsKey(x))
            freq[x]++;
        else
            freq[x] = 1;
    }

    int maxFreq = freq.Values.Max();

    Console.WriteLine(n - maxFreq);
    
}