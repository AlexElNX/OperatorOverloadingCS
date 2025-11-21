namespace dz6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Magazine magazine = new Magazine();
            magazine.enter();
            Console.WriteLine();
            Console.WriteLine(magazine);


            Magazine magazine2 = new Magazine();
            magazine2.enter();
            Console.WriteLine();
            Console.WriteLine(magazine2);



            Magazine magazine3 = magazine + magazine2;
            Console.WriteLine();
            Console.WriteLine(magazine3);


            Console.WriteLine(magazine == magazine2);
            Console.WriteLine(magazine != magazine2);


            Console.WriteLine(magazine > magazine2);
            Console.WriteLine(magazine < magazine2);



            Fraction fraction = new Fraction(3, 2);
            Fraction fraction2 = new Fraction(5, 8);



            Fraction fraction3 = fraction + fraction2;
            Console.WriteLine(fraction3);

            Console.WriteLine(fraction - fraction2);
            Console.WriteLine(fraction / fraction2);
            Console.WriteLine(fraction * fraction2);


            Console.WriteLine(fraction == fraction2);
            Console.WriteLine(fraction != fraction2);

            fraction3 = fraction2;
            Console.WriteLine(fraction3 == fraction2);
        }
    }
}
