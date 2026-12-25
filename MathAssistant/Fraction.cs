
using System;

namespace MathNumbers
{
    [Serializable]
    public struct Fraction : IEquatable<Fraction>
    {
        public decimal Numerator { get; set; }

        private decimal _denominator;

        public decimal Denominator
        {
            readonly get => _denominator == 0m ? 1m : _denominator;

            set
            {
                if (value == 0m)
                    throw new DivideByZeroException(
                        "A zero denominator is undefined.");

                _denominator = value;
            }
        }

        public readonly decimal Value =>
            Numerator / Denominator;

        public readonly Fraction Reciprocal
        {
            get
            {
                if (Numerator == 0m)
                    throw new DivideByZeroException(
                        "A zero fraction has no reciprocal.");

                return new Fraction(Denominator, Numerator);
            }
        }

        /// <summary>
        /// Returns a new fraction representing the same value
        /// in its simplified form.
        /// This instance is not modified.
        /// </summary>
        public readonly Fraction Simplified
        {
            get
            {
                if (Numerator == 0m)
                    return new Fraction(0m, 1m);

                decimal divisor = GreatestCommonDivisor(
                    Numerator,
                    Denominator
                );

                decimal numerator = Numerator / divisor;
                decimal denominator = Denominator / divisor;

                // Normalize the sign when the decimal range allows it.
                if (denominator < 0m &&
                    denominator != decimal.MinValue &&
                    numerator != decimal.MinValue)
                {
                    numerator = -numerator;
                    denominator = -denominator;
                }

                return new Fraction(numerator, denominator);
            }
        }

        public static readonly Fraction Zero = new Fraction(0m, 1m);

        public static readonly Fraction One = new Fraction(1m, 1m);

        public Fraction(decimal numerator, decimal denominator)
        {
            if (denominator == 0m)
                throw new DivideByZeroException(
                    "A zero denominator is undefined.");

            Numerator = numerator;
            _denominator = denominator;
        }

        public Fraction(float numerator, int denominator)
        {
            if (float.IsNaN(numerator) || float.IsInfinity(numerator))
                throw new ArgumentOutOfRangeException(nameof(numerator));

            if (denominator == 0)
                throw new DivideByZeroException(
                    "A zero denominator is undefined.");

            Numerator = (decimal)numerator;
            _denominator = denominator;
        }

        private static decimal GreatestCommonDivisor(decimal a, decimal b)
        {
            while (b != 0m)
            {
                decimal remainder = a % b;

                a = b;
                b = remainder;
            }

            return a < 0m && a != decimal.MinValue ? -a : a;
        }

        /// <summary>
        /// Compares two fractions using their decimal values.
        /// </summary>
        private static int Compare(Fraction a, Fraction b)
        {
            return a.Value.CompareTo(b.Value);
        }

        /// <summary>
        /// Gets the numerator and denominator with a positive denominator
        /// when their signs can safely be normalized.
        /// No simplification is performed.
        /// </summary>
        private static void GetSignNormalizedComponents(
            Fraction value,
            out decimal numerator,
            out decimal denominator)
        {
            numerator = value.Numerator;
            denominator = value.Denominator;

            if (denominator < 0m &&
                numerator != decimal.MinValue &&
                denominator != decimal.MinValue)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
        }

        /// <summary>
        /// Adds two fractions using a common denominator when necessary.
        /// The result is not automatically simplified.
        /// </summary>
        public static Fraction operator +(Fraction a, Fraction b)
        {
            GetSignNormalizedComponents(
                a, out decimal numeratorA, out decimal denominatorA);

            GetSignNormalizedComponents(
                b, out decimal numeratorB, out decimal denominatorB);

            decimal numerator;
            decimal denominator;

            if (denominatorA == denominatorB)
            {
                numerator = numeratorA + numeratorB;
                denominator = denominatorA;
            }
            else
            {
                numerator =
                    numeratorA * denominatorB +
                    numeratorB * denominatorA;

                denominator = denominatorA * denominatorB;
            }

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Subtracts the second fraction from the first.
        /// The result is not automatically simplified.
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            return a + (-b);
        }

        public static Fraction operator -(Fraction a)
        {
            return new Fraction(-a.Numerator, a.Denominator);
        }

        public static Fraction operator *(Fraction a, Fraction b)
        {
            decimal numerator = a.Numerator * b.Numerator;
            decimal denominator = a.Denominator * b.Denominator;

            return new Fraction(numerator, denominator);
        }

        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0m)
                throw new DivideByZeroException();

            return a * b.Reciprocal;
        }

        public static Fraction operator ++(Fraction value)
        {
            return new Fraction(
                value.Numerator + value.Denominator,
                value.Denominator
            );
        }

        public static Fraction operator --(Fraction value)
        {
            return new Fraction(
                value.Numerator - value.Denominator,
                value.Denominator
            );
        }

        public static bool operator ==(Fraction a, Fraction b)
        {
            return Compare(a, b) == 0;
        }

        public static bool operator !=(Fraction a, Fraction b)
        {
            return Compare(a, b) != 0;
        }

        public static bool operator >(Fraction a, Fraction b)
        {
            return Compare(a, b) > 0;
        }

        public static bool operator <(Fraction a, Fraction b)
        {
            return Compare(a, b) < 0;
        }

        public static bool operator >=(Fraction a, Fraction b)
        {
            return Compare(a, b) >= 0;
        }

        public static bool operator <=(Fraction a, Fraction b)
        {
            return Compare(a, b) <= 0;
        }

        public static implicit operator Fraction(Rational value)
        {
            return value.ToFraction();
        }

        public static implicit operator Fraction(decimal value)
        {
            return new Fraction(value, 1m);
        }

        public bool Equals(Fraction other)
        {
            return this == other;
        }

        public override bool Equals(object? obj)
        {
            return obj is Fraction other && this == other;
        }

        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}
