namespace dz6
{
    internal class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }
        public Fraction(int numerator, int denominator)
        {
            if (denominator == 0)
            {
                throw new ArgumentException("Denominator cannot be zero.");
            }
            Numerator = numerator;
            Denominator = denominator;
        }

        public static Fraction operator +(Fraction lhs, Fraction rhs)
            => new Fraction(lhs.Numerator * rhs.Denominator + rhs.Numerator * lhs.Denominator, lhs.Denominator * rhs.Denominator);
        public static Fraction operator -(Fraction lhs, Fraction rhs)
        {
            if (lhs.Denominator == rhs.Denominator)
            {
                return new Fraction(lhs.Numerator - rhs.Numerator, lhs.Denominator);
            }
            else
            {
                return new Fraction((lhs.Numerator * rhs.Denominator) - (rhs.Numerator * lhs.Denominator), lhs.Denominator * rhs.Denominator);
            }
        }
        public static Fraction operator *(Fraction lhs, Fraction rhs)
            => new Fraction(lhs.Numerator * rhs.Numerator, lhs.Denominator * rhs.Denominator);
        public static Fraction operator /(Fraction lhs, Fraction rhs)
            => new Fraction(lhs.Numerator * rhs.Denominator, lhs.Denominator * rhs.Numerator);


        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        public static bool operator ==(Fraction lhs, Fraction rhs) => lhs.Numerator.Equals(rhs.Numerator) && lhs.Denominator.Equals(rhs.Denominator);
        public static bool operator !=(Fraction lhs, Fraction rhs) => !lhs.Numerator.Equals(rhs.Numerator) && !lhs.Denominator.Equals(rhs.Denominator);

    }
}
