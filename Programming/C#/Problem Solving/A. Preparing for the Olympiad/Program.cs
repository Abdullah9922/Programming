
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var arrM = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);
    var arrS = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    int sum = arrM[n-1];
    for(int i=0; i<n-1; i++)
    {
        if (arrM[i] > arrS[i + 1]) sum += arrM[i] - arrS[i + 1];
    }
    Console.WriteLine(sum);
}
