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
            Console.WriteLine("Enter first number");
            var d = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number");
            var c = Convert.ToInt32(Console.ReadLine());
            int b=a.sum(c, d);
            Console.WriteLine($"Sum:{ b}");
        }
    }
}
