namespace ConsoleApp1
{
    internal class Program
    {
        static void Swap<T>(ref T  a,ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
            //(a,b) = (b,a);
        }
        static void Main(string[] args)
        {
            object a = "Hello", b = "World"; 
            //int a = 5, b = 7;
            Console.WriteLine(a + " " + b);
            Swap(ref a,ref b);
            Console.WriteLine(a + " " + b);
        }
    }
     
}
