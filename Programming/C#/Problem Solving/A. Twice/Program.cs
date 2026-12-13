
int tc = int.Parse(Console.ReadLine());

int n;
while (tc-- > 0)
{
    n = int.Parse(Console.ReadLine());
    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);


    Dictionary<int,int> map = new Dictionary<int,int>();
    for(int i = 0; i<arr.Length; i++)
    {
        if (map.ContainsKey(arr[i])) map[arr[i]]++;
        else map.Add(arr[i], 1);
    }

    int ans = 0;
    foreach(int i in map.Values)
    {
        ans += i / 2;
    }

    Console.WriteLine(ans);
}