
int tc = int.Parse(Console.ReadLine());

int n, k;
while (tc-- > 0)
{
    string[] input = Console.ReadLine().Split();
    n = int.Parse(input[0]);
    k = int.Parse(input[1]);

    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    bool flag = true;
    int temp1 = 0;

    for (int i = 1; i < n; i++)
    {
        if (Math.Abs(arr[i] - arr[0]) % k != 0 )
        {
            flag = false;
            temp1 = i;
            break;
        }

    }

    if (flag)
    {
        
        Console.WriteLine("---------------> " + "YES");
        Console.WriteLine("---------------> " + arr[temp1]);

    }
    else Console.WriteLine("---------------> " + "NO");
}
