using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Praictes
{
    public static class LeetCodeEasy
    {


        //public static int SingleNumber(int[] nums)
        //{
        //    if (nums.Length == 1)
        //    {
        //        return nums[0];
        //    }
        //    int num = nums[0];
        //    int pos = 0;
        //    for (int i = 0; i < nums.Length; i++)
        //    {
        //        if (num == nums[i] && pos != i)
        //        {
        //            num = nums[++pos];
        //            i = -1;
        //        }
        //        else { continue; }
        //    }

        //    return num;
        //}
        public static string LongestCommonPrefix(string[] strs)
        {
            string prefix = strs[0];
            foreach (string word in strs)
            {
                for (int i = 0; i < word.Length - 1; i++)
                {
                    if (word[i] == prefix[i])
                    {
                        continue;
                    }
                    else
                    {
                        prefix = prefix.Substring(i - 1);
                    }
                }
            }
            return prefix;
        }
        public static int SingleNumber(int[] nums)
        {
            int result = 0;
            foreach (int num in nums)
            {
                result ^= num; // XOR cancels out duplicates
            }
            return result;
        }

        public static int DifferenceOfSums(int n, int m)
        {
            int sum = 0;
            int sumDiv = 0;
            for (int i = 1; i <= n; i++)
            {
                if (n % m == 0)
                {
                    sumDiv += i;
                }
                else
                {
                    sum += i;
                }
            }
            return sum - sumDiv;
        }

    }
}
