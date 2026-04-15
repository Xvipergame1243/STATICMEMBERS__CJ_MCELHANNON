namespace STATICMEMBERS__CJ_MCELHANNON
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Integers
            Console.WriteLine(calculate.Add(15, 88));
            Console.WriteLine(calculate.Sub(78, 88));
            Console.WriteLine(calculate.Mult(8, 9));
            Console.WriteLine(calculate.Div(77, 9));
            //Floats
            Console.WriteLine(calculate.Add(15.55f, 88.65f));
            Console.WriteLine(calculate.Sub(78.45f, 88.89f));
            Console.WriteLine(calculate.Mult(8.99f, 9.65f));
            Console.WriteLine(calculate.Div(77.265f, 8.0f));
        }
           
    }
}
