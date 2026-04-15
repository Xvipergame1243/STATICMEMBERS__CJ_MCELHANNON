namespace STATICMEMBERS__CJ_MCELHANNON
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Integers
            Console.WriteLine("Integers:"); // Shows the string "Integers:" to the console
            Console.WriteLine(calculate.Add(15, 88)); // Calls the Add method of the calculate class with arguments 15 and 88, and writes the result to the console
            Console.WriteLine(calculate.Sub(78, 88)); //    Calls the Sub method of the calculate class with arguments 78 and 88, and writes the result to the console
            Console.WriteLine(calculate.Mult(8, 9));//    Calls the Mult method of the calculate class with arguments 8 and 9, and writes the result to the console
            Console.WriteLine(calculate.Div(77, 9)); //    Calls the Div method of the calculate class with arguments 77 and 9, and writes the result to the console
            //Floats
            Console.WriteLine("Floats:"); // Shows the string "Floats:" to the console
            Console.WriteLine(calculate.Add(15.55f, 88.65f)); // Calls the Add method of the calculate class with arguments 15.55f and 88.65f, and writes the result to the console
            Console.WriteLine(calculate.Sub(78.45f, 88.89f));  //    Calls the Sub method of the calculate class with arguments 78.45f and 88.89f, and writes the result to the console
            Console.WriteLine(calculate.Mult(8.99f, 9.65f));//    Calls the Mult method of the calculate class with arguments 8.99f and 9.65f, and writes the result to the console
            Console.WriteLine(calculate.Div(77.265f, 8.0f)); //    Calls the Div method of the calculate class with arguments 77.265f and 8.0f, and writes the result to the console
        }
           
    }
}
