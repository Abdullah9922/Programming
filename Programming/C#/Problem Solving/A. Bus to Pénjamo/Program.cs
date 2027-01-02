
int tc = int.Parse(Console.ReadLine());

int n, r;
while (tc-- > 0)
{
    string[] input = Console.ReadLine().Split();
    n = int.Parse(input[0]);
    r = int.Parse(input[1]);

    var arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);




    int leftalone = 0;
    int happy = 0;
    for (int k = 0; k < n; k++)
    {

        happy += (arr[k] / 2) * 2;
        r -= arr[k] / 2;
        leftalone += arr[k] % 2;
    }
    if (leftalone > r)
        happy += r * 2 - leftalone;
    else
        happy += leftalone;
    Console.WriteLine(happy);



    //int countOdd = arr.Count(x => x % 2 != 0);

    //int ans = 0;
    //for(int i=0; i<n; i++)
    //{
    //    if (arr[i] % 2 == 0)
    //    {
    //        ans += arr[i];
    //        r -= arr[i] / 2;
    //        arr[i] = 0;
    //    }
    //    else
    //    {
    //        ans += arr[i];
    //        ans--;
    //        if(arr[i] > 1) r -= arr[i] / 2;
    //        arr[i] = 1;
    //    }
    //}

    //for(int i=0; i<n; i++)
    //{
    //    Console.Write(" " + arr[i]);
    //}
    //Console.WriteLine("--------------> " + ans);
    //Console.WriteLine("------------- r -> " + r);


    //int happy = 0;
    //int index = 0;
    //bool unhappy = false;

    //while(r-- > 0)
    //{

    //    if (unhappy &&  arr[index] % 2 != 0)
    //    {
    //        arr[index] -= 1;
    //        unhappy = false;
    //        continue;
    //    }

    //    if (arr[index] % 2 != 0)
    //    {
    //        unhappy = true;
    //    }

    //    happy += arr[index] ;
    //    index++;

    //}

    //Console.WriteLine("--------------> " + happy);
}