using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'angryChildren' function below.
     *
     * The function is expected to return a LONG_INTEGER.
     * The function accepts following parameters:
     *  1. INTEGER k
     *  2. INTEGER_ARRAY packets
     */

    public static long angryChildren(int k, List<int> packets)
    {
         // Sort the packets first
    packets.Sort();
    
    int n = packets.Count;
    
    // If we need to select all packets, unfairness is simply max - min
    if (k == n)
    {
        return (long)packets[n - 1] - packets[0];
    }
    
    // Calculate prefix sum to help with efficient sum calculations
    long[] prefixSum = new long[n];
    prefixSum[0] = packets[0];
    for (int i = 1; i < n; i++)
    {
        prefixSum[i] = prefixSum[i - 1] + packets[i];
    }
    
    // Calculate initial unfairness for first window of size k
    long currentUnfairness = 0;
    for (int i = 0; i < k; i++)
    {
        currentUnfairness += (long)packets[i] * i - (prefixSum[i] - packets[i]);
    }
    
    long minUnfairness = currentUnfairness;
    
    // Slide the window and update unfairness
    for (int i = k; i < n; i++)
    {
        // Remove contribution of element leaving the window (i-k)
        currentUnfairness -= (prefixSum[i - 1] - prefixSum[i - k]) - (long)packets[i - k] * (k - 1);
        
        // Add contribution of new element entering the window (i)
        currentUnfairness += (long)packets[i] * (k - 1) - (prefixSum[i - 1] - prefixSum[i - k]);
        
        minUnfairness = Math.Min(minUnfairness, currentUnfairness);
    }
    
    return minUnfairness;
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        int n = Convert.ToInt32(Console.ReadLine().Trim());

        int k = Convert.ToInt32(Console.ReadLine().Trim());

        List<int> packets = new List<int>();

        for (int i = 0; i < n; i++)
        {
            int packetsItem = Convert.ToInt32(Console.ReadLine().Trim());
            packets.Add(packetsItem);
        }

        long result = Result.angryChildren(k, packets);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
