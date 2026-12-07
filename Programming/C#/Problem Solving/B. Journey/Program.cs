
int tc = int.Parse(Console.ReadLine());

long n,a,b,c;
while (tc-- > 0)
{
    string[] input = Console.ReadLine().Split();
    n = long.Parse(input[0]);
    a = long.Parse(input[1]);
    b = long.Parse(input[2]);
    c = long.Parse(input[3]);

    long sum = a + b + c;

    if (sum == n) Console.WriteLine(3);
    else if(sum > n)
    {
        if (a >= n) Console.WriteLine(1);
        else if ((a + b) >= n) Console.WriteLine(2);
        else  Console.WriteLine(3);
    }
    else
    {
        if(n % sum == 0) Console.WriteLine((n/sum)*3);
        else
        {
            long ans = n / sum;
            ans *= 3;
            n %= sum;

            if (a >= n) Console.WriteLine(ans + 1);
            else if ((a+b) >= n) Console.WriteLine(ans + 2);
            else Console.WriteLine(ans + 3);

        }
        
    }
}