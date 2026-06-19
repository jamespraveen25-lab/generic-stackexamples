using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace generic_stackexamples
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack <string> stack = new Stack<string>();
            stack.Push("james");
            stack.Push("praveen");
            stack.Push("deeepu");
            stack.Push("likitha");
            Console.WriteLine("stack elements are");
            foreach (var item in stack)
            {
                Console.WriteLine(item);

            }
            Console.WriteLine("pop an element" + stack.Pop());
            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("peek an element"+stack.Peek());
            Console.WriteLine("count"+stack.Count);
            stack.Clear();
            Console.WriteLine("count"+stack.Count);

        }
    }
}
