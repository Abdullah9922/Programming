int NT = int.Parse(Console.ReadLine());

List<int> sqs = new List<int>();

for (int k = 1; k * k <= 100000; k += 2)
{
    sqs.Add(k * k);
}

while (NT-- > 0)
{
    int n = int.Parse(Console.ReadLine());
    int[] a = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

    int answer = 0;
    int curSum = 0;

    foreach (int x in a)
    {
        curSum += x;

        if (sqs.Contains(curSum))
        {
            answer++;
        }
    }

    Console.WriteLine(answer);
}