
int tc = int.Parse(Console.ReadLine());

int a, b;
while (tc-- > 0)
{
    string[] input = Console.ReadLine().Split();
    a = int.Parse(input[0]);
    b = int.Parse(input[1]);

    if( a >= b )
    {
        Console.WriteLine(a);
        continue;
    }

    int temp = 0;
    bool flag = true;
    for(int i = 2; i<= a; i++)
    {
        temp = 2 * i;
        if(a >= (b - temp))
        {
            Console.WriteLine(a - i);
            flag = false;
            break;
        }
    }
    if( flag ) Console.WriteLine(0);
}