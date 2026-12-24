
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    bool flag = true;
    for (int i = 0; i < arr.Length-1; i++)
    {
        if (Math.Abs(arr[i] - arr[i + 1]) != 5 && Math.Abs(arr[i] - arr[i + 1]) != 7)
        { 
            Console.WriteLine("NO");
            flag = false;
            break;
        }
    }

    if(flag) Console.WriteLine("YES");
}
