using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LeetCode
{
    internal class AddTwoNum
    {
        public int sum(int num1,int num2)
        {
            return num1 + num2;
        }
    }
    public class B
    {
        public static void Main1()
        {
            AddTwoNum a = new AddTwoNum();
            int b=a.sum(2, 7);
            Console.WriteLine(b);
        }
    }
}
