//using System;
//using System.Globalization;

//class Program
//{
//    public static void Main(string[] args)
//    {
//        string input = Console.ReadLine();

//        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
//        string result = textInfo.ToTitleCase(input.ToLower());

//        Console.WriteLine(result);
//    }
//}

using System;
using System.Diagnostics.CodeAnalysis;
class Program {
    public static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        for(int i = 0; i < n; i++)
        {
            arr[i] = int.Parse(Console.ReadLine());
        }
        int maxi = int.MinValue;
        int sum = 0;
        for(int i = 0; i < n; i++)
        {
            sum += arr[i];
            if (sum < 0)
            {
                sum = 0;
            }
            maxi = Math.Max(maxi, sum);
        }
        Console.WriteLine(maxi);
    }
}