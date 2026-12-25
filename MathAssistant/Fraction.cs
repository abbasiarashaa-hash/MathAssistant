
using System;

namespace MathNumbers
{
    /// <summary>
    /// Represents a fraction using decimal numerator and denominator values.
    /// Numerator and denominator values are preserved without automatic simplification.
    /// The Simplified property returns a new simplified representation.
    /// A default instance represents zero (0/1).
    /// </summary>
    [Serializable]
    public struct Fraction : IEquatable<Fraction>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the numerator of the fraction.
        /// </summary>
        public decimal Numerator { get; set; }

        private decimal _denominator;

        /// <summary>
        /// Gets or sets the denominator of the fraction.
        /// A zero denominator is not allowed.
        /// If the backing field is zero, the getter returns one.
        /// This allows a default-initialized instance to represent zero (0/1).
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when attempting to set the denominator to zero.
        /// </exception>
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

        /// <summary>
        /// Gets the decimal representation of this fraction.
        /// </summary>
        public readonly decimal Value =>
            Numerator / Denominator;

        /// <summary>
        /// Gets the reciprocal of this fraction.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the numerator is zero.
        /// </exception>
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
        /// Gets a new fraction representing the same value
        /// in its simplified form.
        /// This instance is not modified.
        /// </summary>
        public readonly Fraction Simplified
        {
            get
            {
                decimal numerator = Numerator;
                decimal denominator = Denominator;

                // Every zero fraction has the canonical form 0/1.
                if (numerator == 0m)
                    return new Fraction(0m, 1m);

                decimal gcd = GCD(
                    Math.Abs(numerator),
                    Math.Abs(denominator));

                numerator /= gcd;
                denominator /= gcd;

                // Move the negative sign to the numerator when possible.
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

        #endregion

        #region Static Fields

        /// <summary>
        /// Represents the fraction zero (0/1).
        /// </summary>
        public static readonly Fraction Zero = new Fraction(0m, 1m);

        /// <summary>
        /// Represents the fraction one (1/1).
        /// </summary>
        public static readonly Fraction One = new Fraction(1m, 1m);

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new fraction using the specified numerator
        /// and denominator.
        /// The original values are preserved without simplification.
        /// </summary>
        /// <param name="numerator">The numerator.</param>
        /// <param name="denominator">The denominator.</param>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        public Fraction(decimal numerator, decimal denominator)
        {
            if (denominator == 0m)
                throw new DivideByZeroException(
                    "A zero denominator is undefined.");

            Numerator = numerator;
            _denominator = denominator;
        }

        /// <summary>
        /// Initializes a new fraction using a floating-point numerator
        /// and an integer denominator.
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
                throw new DivideByZeroException(
                    "A zero denominator is undefined.");

            Numerator = (decimal)numerator;
            _denominator = denominator;
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Calculates the greatest common divisor (GCD)
        /// using the Euclidean algorithm.
        /// </summary>
        private static decimal GCD(decimal a, decimal b)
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
        /// <returns>
        /// A negative value if a is smaller than b,
        /// zero if they are equal,
        /// and a positive value if a is greater than b.
        /// </returns>
        private static int Compare(Fraction a, Fraction b)
        {
            return a.Value.CompareTo(b.Value);
        }

        /// <summary>
        /// Gets the numerator and denominator with a positive denominator.
        /// No simplification is performed.
        /// </summary>
        private static void GetSignNormalizedComponents(
            Fraction value,
            out decimal numerator,
            out decimal denominator)
        {
            numerator = value.Numerator;
            denominator = value.Denominator;

            // Move the negative sign from the denominator to the numerator.
            if (denominator < 0m &&
                numerator != decimal.MinValue &&
                denominator != decimal.MinValue)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
        }

        #endregion

        #region Operator Overloads

        /// <summary>
        /// Adds two fractions using a common denominator.
        /// Equal denominators are handled directly.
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

            // Check whether the denominators are equal.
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
        /// Subtracts the second fraction from the first
        /// by adding its negated value.
        /// </summary>
        public static Fraction operator -(Fraction a, Fraction b)
        {
            return a + (-b);
        }

        /// <summary>
        /// Negates a fraction by changing the sign of its numerator.
        /// </summary>
        public static Fraction operator -(Fraction value)
        {
            return new Fraction(-value.Numerator, value.Denominator);
        }

        /// <summary>
        /// Multiplies two fractions.
        /// The result is not automatically simplified.
        /// </summary>
        public static Fraction operator *(Fraction a, Fraction b)
        {
            decimal numerator = a.Numerator * b.Numerator;
            decimal denominator = a.Denominator * b.Denominator;

            return new Fraction(numerator, denominator);
        }

        /// <summary>
        /// Divides one fraction by another
        /// by multiplying the first fraction by the reciprocal of the second.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the second fraction is zero.
        /// </exception>
        public static Fraction operator /(Fraction a, Fraction b)
        {
            if (b.Numerator == 0m)
                throw new DivideByZeroException();

            return a * b.Reciprocal;
        }

        /// <summary>
        /// Increments a fraction by adding one.
        /// The denominator remains unchanged.
        /// </summary>
        public static Fraction operator ++(Fraction value)
        {
            return new Fraction(
                value.Numerator + value.Denominator,
                value.Denominator);
        }

        /// <summary>
        /// Decrements a fraction by subtracting one.
        /// The denominator remains unchanged.
        /// </summary>
        public static Fraction operator --(Fraction value)
        {
            return new Fraction(
                value.Numerator - value.Denominator,
                value.Denominator);
        }

        /// <summary>
        /// Determines whether two fractions represent the same value.
        /// </summary>
        public static bool operator ==(Fraction a, Fraction b)
        {
            return Compare(a, b) == 0;
        }

        /// <summary>
        /// Determines whether two fractions represent different values.
        /// </summary>
        public static bool operator !=(Fraction a, Fraction b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Determines whether the first fraction is greater than the second.
        /// </summary>
        public static bool operator >(Fraction a, Fraction b)
        {
            return Compare(a, b) > 0;
        }

        /// <summary>
        /// Determines whether the first fraction is less than the second.
        /// </summary>
        public static bool operator <(Fraction a, Fraction b)
        {
            return Compare(a, b) < 0;
        }

        /// <summary>
        /// Determines whether the first fraction is greater than or equal to the second.
        /// </summary>
        public static bool operator >=(Fraction a, Fraction b)
        {
            return Compare(a, b) >= 0;
        }

        /// <summary>
        /// Determines whether the first fraction is less than or equal to the second.
        /// </summary>
        public static bool operator <=(Fraction a, Fraction b)
        {
            return Compare(a, b) <= 0;
        }

        #endregion

        #region Conversion Operators

        /// <summary>
        /// Implicitly converts a Rational number into a Fraction.
        /// </summary>
        public static implicit operator Fraction(Rational value)
        {
            return value.ToFraction();
        }

        /// <summary>
        /// Implicitly converts a decimal value into a Fraction.
        /// The decimal value becomes the numerator with a denominator of one.
        /// </summary>
        public static implicit operator Fraction(decimal value)
        {
            return new Fraction(value, 1m);
        }

        #endregion

        #region Equality and Hashing

        /// <summary>
        /// Determines whether this instance is equal to another Fraction.
        /// </summary>
        public bool Equals(Fraction other)
        {
            return this == other;
        }

        /// <summary>
        /// Determines whether this instance is equal to the specified object.
        /// </summary>
        public override bool Equals(object? obj)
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

        #endregion

        #region Formatting

        /// <summary>
        /// Returns the fraction in numerator/denominator format.
        /// </summary>
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        #endregion
    }
}
