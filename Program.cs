// You want to maximize your profit by choosing a single day to buy one stock and
// choosing a different day in the future to sell that stock.
//Return the maximum profit you can achieve from this transaction. If you cannot achieve any profit, return 0.

using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter stock prices separated by spaces (e.g. 7 1 5 3 6 4):");
        string input = Console.ReadLine();

        // Convert the input string into an integer array
        int[] prices = Array.ConvertAll(input.Split(' '), int.Parse);

        int maxProfit = MaxProfit(prices);

        Console.WriteLine($"Maximum Profit: {maxProfit}");
    }

    static int MaxProfit(int[] prices)
    {
        int minPrice = int.MaxValue;
        int maxProfit = 0;

        foreach (int price in prices)
        {
            if (price < minPrice)
                minPrice = price;
            else if (price - minPrice > maxProfit)
                maxProfit = price - minPrice;
        }

        return maxProfit;
    }
}
