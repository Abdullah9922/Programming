
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    int count0 = arr.Count(x => x == 0);

    if (count0 == n) Console.WriteLine(0);
    else if (count0 == (n - 1)) Console.WriteLine(1);
    else if (count0 == 0) Console.WriteLine(arr.Min());
    else
    {
        bool flag = true;
        bool flag2 = false;
        bool flag3 = false;
        bool flag4 = false;
        for (int i = 0; i < n; i++)
        {
            if ((i + 1) <= (n - 1) && arr[i] != 0 && arr[i + 1] == 0 && (i + 1) != (n - 1))
            { flag = false; break; }

            if (arr[i] != 0) flag2 = true; // 0000 
            if (flag2 && arr[i] != 0) flag3 = true; // 00001
            if (flag2 && flag3 && arr[i] == 0) flag4 = true; // 00001110
            if (flag2 && flag3 && flag4 && arr[i] != 0) { flag = false; break; }
        }

        if (flag) Console.WriteLine(1);
        else Console.WriteLine(2);
    }
}
