using System.Runtime.InteropServices.JavaScript;
using static FilterAndTransform.Filter;

namespace FilterAndTransform
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //var numbers = new List<int> { 1, 2, 3, 10, 11, 12, 13};
            //var NewNumber = new List<int>();
            //var filter = new Filter(FilterType.IsOdd);

            //Tarsfrom tarsfrom = new Tarsfrom();
            //foreach (var number in numbers)
            //{
            //    if(!filter.FilterAction(number))
            //        continue;
            //    NewNumber.Add(tarsfrom.transformAction(number));
            //}

            Action <string> shout = n => Console.WriteLine(n.ToUpper());
            Action <string> greet = name => Console.WriteLine($"Hello {name}");
            Action<string> greetAndShout = shout + greet;
            greetAndShout("Student");


        }
    }
}
