
int tc = int.Parse(Console.ReadLine());

int n, k;
while (tc-- > 0)
{
    string[] input = Console.ReadLine().Split();
    n = int.Parse(input[0]);
    k = int.Parse(input[1]);
    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    Array.Sort(arr);
    Array.Reverse(arr);

    int sum = 0;
    for(int i=0; i<arr.Length; i++)
    {
        if ((sum + arr[i]) <= k) sum += arr[i];
        else break;
    }

    Console.WriteLine(k - sum);
}
