
int tc = int.Parse(Console.ReadLine());

int n, m;
while (tc-- > 0)
{
    string[] input = Console.ReadLine().Split();
    n = int.Parse(input[0]);
    m = int.Parse(input[1]);

    string s;
    int tempLen = 0;
    int mainLen = 0;
    int ans = 0;
    bool flag = true;
    while (n-- > 0)
    {
        s = Console.ReadLine();
        tempLen = s.Length;

        if (tempLen + mainLen <= m && flag)
        {
            mainLen += tempLen;
            ans++;
        }
        else flag = false;
    }

    Console.WriteLine(ans);
}