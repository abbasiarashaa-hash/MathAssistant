using System;
// Git GUI practice
namespace MathNumbers
{
    /// <summary>
    /// Represents a fraction using decimal numerator and denominator values.
    /// Unlike Rational, this type does not automatically simplify fractions.
    /// </summary>
    [Serializable]
    public struct Fraction : IEquatable<Fraction>
    {
        /// <summary>
        /// Gets or sets the numerator of the fraction.
        /// </summary>
        public decimal Numerator { get; set; }

        private decimal _denominator;

        /// <summary>
        /// Gets or sets the denominator of the fraction.
        /// The denominator cannot be zero.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when attempting to set the denominator to zero.
        /// </exception>
        public decimal Denominator
        {
            readonly get => _denominator;
            set
            {
                if (value == 0m)
                    throw new DivideByZeroException("A zero denominator is undefined.");

                _denominator = value;
            }
        }

        /// <summary>
        /// Gets the decimal representation of this fraction.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        public readonly decimal Value
        {
            get
            {
                if (Denominator == 0m)
                    throw new DivideByZeroException();

                return Numerator / Denominator;
            }
        }

        /// <summary>
        /// Gets the reciprocal of this fraction by swapping its numerator and denominator.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the numerator is zero.
        /// </exception>
        public readonly Fraction Reciprocal
        {
            get
            {
                if (Numerator == 0)
                    throw new DivideByZeroException();

                return new Fraction(Denominator, Numerator);
            }
        }

        /// <summary>
        /// Returns a new fraction representing the same value in its simplified form.
        /// This instance is not modified.
        /// </summary>
        /// <returns>A new, simplified fraction.</returns>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        public readonly Fraction GetSimplified()
        {
            // A default(Fraction) can have a zero denominator.
            if (Denominator == 0m)
                throw new DivideByZeroException("A zero denominator is undefined.");

            // Every zero fraction has the canonical simplified form 0/1.
            if (Numerator == 0m)
                return new Fraction(0m, 1m);

            decimal divisor = GreatestCommonDivisor(Numerator, Denominator);
            decimal numerator = Numerator / divisor;
            decimal denominator = Denominator / divisor;

            // Keep the denominator positive when the decimal range allows it.
            // decimal.MinValue has no positive counterpart representable by decimal.
            if (denominator < 0m &&
                denominator != decimal.MinValue &&
                numerator != decimal.MinValue)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Finds the greatest common divisor using the Euclidean algorithm.
        /// The returned divisor can be negative only when its positive magnitude
        /// cannot be represented by decimal (decimal.MinValue).
        /// </summary>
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
        /// Represents the fraction zero (0/1).
        /// </summary>
        public static readonly Fraction Zero = new Fraction(0m, 1m);

        /// <summary>
        /// Represents the fraction one (1/1).
        /// </summary>
        public static readonly Fraction One = new Fraction(1m, 1m);

        /// <summary>
        /// Initializes a new fraction using the specified decimal numerator and denominator.
        /// The denominator must not be zero.
        /// The original numerator and denominator values are preserved without simplification.
        /// </summary>
        /// <param name="numerator">The numerator of the fraction.</param>
        /// <param name="denominator">The denominator of the fraction.</param>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        public Fraction(decimal numerator, decimal denominator)
        {
            if (denominator == 0m)
                throw new DivideByZeroException("A zero denominator is undefined.");

            Numerator = numerator;
            // The denominator was validated above; initialize its backing field.
            _denominator = denominator;
        }

        /// <summary>
        /// Initializes a new fraction using a floating-point numerator and an integer denominator.
        /// The numerator is explicitly converted to decimal.
        /// </summary>
        /// <param name="numerator">The floating-point numerator.</param>
        /// <param name="denominator">The integer denominator.</param>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the numerator is NaN or Infinity.
        /// </exception>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        public Fraction(float numerator, int denominator)
        {
            if (float.IsNaN(numerator) || float.IsInfinity(numerator))
                throw new ArgumentOutOfRangeException(nameof(numerator));

            if (denominator == 0)
                throw new DivideByZeroException("A zero denominator is undefined.");

            Numerator = (decimal)numerator;
            // The denominator was validated above; initialize its backing field.
            _denominator = denominator;
        }

        /// <summary>
        /// Adds two fractions using a common denominator.
        /// The resulting numerator and denominator are not automatically simplified.
        /// </summary>
        public static Fraction operator +(Fraction a, Fraction b)
        {
            decimal numerator = a.Numerator * b.Denominator + b.Numerator * a.Denominator;
            decimal denominator = a.Denominator * b.Denominator;

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Increments a fraction by adding one to its value.
        /// The denominator remains unchanged.
        /// </summary>
        /// <param name="value">The fraction to increment.</param>
        /// <returns>A new fraction representing the incremented value.</returns>
        public static Fraction operator ++(Fraction value)
        {
            return new Fraction(value.Numerator + value.Denominator, value.Denominator);
        }

        /// <summary>
        /// Decrements a fraction by subtracting one from its value.
        /// The denominator remains unchanged.
        /// </summary>
        /// <param name="value">The fraction to decrement.</param>
        /// <returns>A new fraction representing the decremented value.</returns>
        public static Fraction operator --(Fraction value)
        {
            return new Fraction(value.Numerator - value.Denominator, value.Denominator);
        }

        /// <summary>
        /// Subtracts the second fraction from the first.
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            return a + (-b);
        }

        /// <summary>
        /// Negates a fraction by changing the sign of its numerator.
        /// </summary>
        public static Fraction operator -(Fraction a)
        {
            return new Fraction(-a.Numerator, a.Denominator);
        }

        /// <summary>
        /// Multiplies two fractions by multiplying their numerators and denominators.
        /// The resulting fraction is not automatically simplified.
        /// </summary>
        public static Fraction operator *(Fraction a, Fraction b)
        {
            decimal numerator = a.Numerator * b.Numerator;
            decimal denominator = a.Denominator * b.Denominator;

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Divides one fraction by another.
        /// Division is performed by multiplying the first fraction
        /// by the reciprocal of the second fraction.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the second fraction is zero.
        /// </exception>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException();

            return a * b.Reciprocal;
        }

        /// <summary>
        /// Determines whether two fractions represent the same value.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator ==(Fraction a, Fraction b)
        {
            return a.Value == b.Value;
        }

        /// <summary>
        /// Determines whether two fractions represent different values.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Determines whether the first fraction is greater than the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator >(Fraction a, Fraction b)
        {
            return a.Value > b.Value;
        }

        /// <summary>
        /// Determines whether the first fraction is less than the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator <(Fraction a, Fraction b)
        {
            return a.Value < b.Value;
        }

        /// <summary>
        /// Determines whether the first fraction is greater than or equal to the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator >=(Fraction a, Fraction b)
        {
            return a.Value >= b.Value;
        }

        /// <summary>
        /// Determines whether the first fraction is less than or equal to the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator <=(Fraction a, Fraction b)
        {
            return a.Value <= b.Value;
        }

        /// <summary>
        /// Implicitly converts a Rational number into a Fraction.
        /// The numerator and denominator are preserved without simplification.
        /// </summary>
        /// <param name="value">The Rational number to convert.</param>
        /// <returns>A new Fraction representing the same rational value.</returns>
        public static implicit operator Fraction(Rational value)
        {
            return value.ToFraction();
        }

        /// <summary>
        /// Implicitly converts a decimal value into a Fraction.
        /// The decimal value becomes the numerator, with a denominator of one.
        /// </summary>
        /// <param name="value">The decimal value to convert.</param>
        /// <returns>A new Fraction representing the specified decimal value.</returns>
        public static implicit operator Fraction(decimal value)
        {
            return new Fraction(value, 1m);
        }

        /// <summary>
        /// Determines whether this instance is equal to another Fraction instance.
        /// </summary>
        public bool Equals(Fraction other)
        {
            return this == other;
        }

        /// <summary>
        /// Determines whether this instance is equal to the specified object.
        /// </summary>
        public override bool Equals(object obj)
        {
            return obj is Fraction other && this == other;
        }

        /// <summary>
        /// Returns a hash code based on the decimal value of this fraction.
        /// </summary>
        public override int GetHashCode()
        {
            return Value.GetHashCode();
        }

        /// <summary>
        /// Returns the fraction as a string in numerator/denominator format.
        /// </summary>
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
}
