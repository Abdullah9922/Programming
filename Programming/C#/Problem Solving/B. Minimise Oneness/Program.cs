
using System.Text;

int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());

    StringBuilder sb = new StringBuilder();
   
    for (int i = 1; i <= n; i++)
    {
        if (i == 2) sb.Append('1');
        else sb.Append('0');
    }

    Console.WriteLine(sb.ToString());
}