
using System;

namespace MathNumbers
{
    /// <summary>
    /// Represents a rational number as a ratio of two integers.
    /// The fraction is automatically simplified using the greatest common divisor (GCD).
    /// </summary>
    [Serializable]
    public struct Rational : IEquatable<Rational>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the numerator of the rational number.
        /// </summary>
        public int Numerator { get; set; }

        private int _denominator;

        /// <summary>
        /// Gets or sets the denominator of the rational number.
        /// A zero denominator is undefined.
        /// </summary>
        public int Denominator
        {
            readonly get => _denominator;

            set
            {
                if (value == 0)
                    throw new DivideByZeroException("A zero denominator is undefined.");

                _denominator = value;
            }
        }

        /// <summary>
        /// Gets the decimal representation of this rational number.
        /// </summary>
        public readonly decimal Value => (decimal)Numerator / _denominator;

        /// <summary>
        /// Gets the reciprocal of this rational number.
        /// Throws DivideByZeroException if the numerator is zero.
        /// </summary>
        public readonly Rational Reciprocal
        {
            get
            {
                if (Numerator == 0)
                    throw new DivideByZeroException();

                return new Rational(_denominator, Numerator);
            }
        }

        #endregion

        #region Static Fields

        /// <summary>
        /// Represents the rational number zero (0/1).
        /// </summary>
        public static readonly Rational Zero = new Rational(0, 1);

        /// <summary>
        /// Represents the rational number one (1/1).
        /// </summary>
        public static readonly Rational One = new Rational(1, 1);

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes a new rational number using the specified numerator and denominator.
        /// The denominator must not be zero.
        /// The resulting fraction is simplified and its denominator is normalized to be positive.
        /// </summary>
        /// <param name="numerator">The numerator of the rational number.</param>
        /// <param name="denominator">The denominator of the rational number.</param>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Thrown when normalization or simplification exceeds the range of Int32.
        /// </exception>
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException("A zero denominator is undefined.");

            // Normalize the sign so that the denominator is always positive.
            if (denominator < 0)
            {
                numerator = checked(-numerator);
                denominator = checked(-denominator);
            }

            // Find the greatest common divisor to reduce the fraction.
            int gcd = GCD(numerator, denominator);

            this.Numerator = numerator / gcd;
            this._denominator = denominator / gcd;
        }

        /// <summary>
        /// Converts a floating-point number into a rational number
        /// by rounding it to the specified number of decimal places.
        /// </summary>
        /// <param name="number">The floating-point number to convert.</param>
        /// <param name="decimalPlaces">The number of decimal places to preserve. Must be between 0 and 9.</param>
        /// <returns>A simplified rational approximation of the input number.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the input is NaN, Infinity, or decimalPlaces is outside the supported range.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Thrown when the resulting numerator exceeds the range of Int32.
        /// </exception>
        public static Rational FromFloat(float number, int decimalPlaces = 4)
        {
            if (float.IsNaN(number) || float.IsInfinity(number))
                throw new ArgumentOutOfRangeException(nameof(number));

            if (decimalPlaces < 0 || decimalPlaces > 9)
                throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

            // Calculate 10 raised to the power of decimalPlaces.
            decimal multiplier = 1m;

            for (int i = 0; i < decimalPlaces; i++)
                multiplier *= 10m;

            // Round the input before converting it into an integer ratio.
            decimal rounded = Math.Round((decimal)number, decimalPlaces, MidpointRounding.AwayFromZero);

            int numerator = checked((int)(rounded * multiplier));
            int denominator = checked((int)multiplier);

            return new Rational(numerator, denominator);
        }

        /// <summary>
        /// Converts a decimal number into a rational number
        /// by extracting its stored decimal scale.
        /// </summary>
        /// <param name="number">The decimal number to convert.</param>
        /// <returns>A simplified rational representation of the input.</returns>
        /// <remarks>
        /// This method uses the decimal scale to construct a power-of-ten denominator.
        /// The resulting numerator and denominator must fit within Int32.
        /// </remarks>
        /// <exception cref="OverflowException">
        /// Thrown when the denominator or numerator exceeds the range of Int32.
        /// </exception>
        public static Rational DecimalToFraction(decimal number)
        {
            // Extract the internal 32-bit representation of the decimal value.
            int[] bits = decimal.GetBits(number);

            // The scale is stored in bits 16 through 23 of the flags word.
            int decimalPlaces = (bits[3] >> 16) & 0xFF;

            // Construct the denominator as 10^decimalPlaces.
            int denominator = 1;

            for (int i = 0; i < decimalPlaces; i++)
                denominator = checked(denominator * 10);

            // Scale the decimal value into an integer numerator.
            decimal numerator = number * denominator;

            return new Rational(checked((int)numerator), denominator);
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Calculates the greatest common divisor (GCD) of two integers
        /// using the Euclidean algorithm.
        /// </summary>
        /// <param name="a">The first integer.</param>
        /// <param name="b">The second integer.</param>
        /// <returns>The greatest common divisor of the absolute values of the inputs.</returns>
        private static int GCD(int a, int b)
        {
            // Use long to safely handle the absolute value of int.MinValue.
            long x = Math.Abs((long)a);
            long y = Math.Abs((long)b);

            // Repeatedly replace the pair with (y, x % y)
            // until the remainder becomes zero.
            while (y != 0)
            {
                long remainder = x % y;
                x = y;
                y = remainder;
            }

            return checked((int)x);
        }

        /// <summary>
        /// Calculates the greatest common divisor (GCD)
        /// of two non-negative long integers
        /// using the Euclidean algorithm.
        /// </summary>
        /// <param name="a">The first non-negative integer.</param>
        /// <param name="b">The second non-negative integer.</param>
        /// <returns>The greatest common divisor of the inputs.</returns>

        private static long GCD(long a, long b)
        {
            while (b != 0)
            {
                long remainder = a % b;

                a = b;
                b = remainder;
            }

            return a;
        }

        #endregion

        #region Operator Overloads

        /// <summary>
        /// Multiplies two rational numbers.
        /// The result is automatically simplified by the constructor.
        /// </summary>
        public static Rational operator *(Rational a, Rational b)
        {
            // Use long for intermediate calculations to reduce the risk of Int32 overflow.
            long numerator = (long)a.Numerator * b.Numerator;
            long denominator = (long)a._denominator * b._denominator;

            return new Rational(checked((int)numerator), checked((int)denominator));
        }

        /// <summary>
        /// Divides one rational number by another.
        /// Division is performed by multiplying the first number
        /// by the reciprocal of the second number.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the second rational number is zero.
        /// </exception>
        public static Rational operator /(Rational a, Rational b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException();

            return a * b.Reciprocal;
        }

        /// <summary>
        /// Adds two rational numbers using a common denominator.
        /// </summary>
        public static Rational operator +(Rational a, Rational b)
        {
            long numerator = (long)a.Numerator * b._denominator + (long)b.Numerator * a._denominator;
            long denominator = (long)a._denominator * b._denominator;

            return new Rational(checked((int)numerator), checked((int)denominator));
        }

        /// <summary>
        /// Subtracts the second rational number from the first.
        /// </summary>
        public static Rational operator -(Rational a, Rational b)
        {
            return a + (-b);
        }

        /// <summary>
        /// Negates a rational number by changing the sign of its numerator.
        /// </summary>
        public static Rational operator -(Rational a)
        {
            return new Rational(checked(-a.Numerator), a._denominator);
        }

        /// <summary>
        /// Determines whether two rational numbers represent the same mathematical value.
        /// </summary>
        /// <remarks>
        /// Equality is determined by exact cross multiplication,
        /// without converting the values to decimal.
        /// </remarks>
        public static bool operator ==(Rational a, Rational b)
        {
            if (a.Denominator == 0 || b.Denominator == 0)
            {
                return a.Numerator == b.Numerator &&
                       a.Denominator == b.Denominator;
            }

            return (long)a.Numerator * b.Denominator ==
                   (long)b.Numerator * a.Denominator;
        }

        /// <summary>
        /// Determines whether two rational numbers represent different mathematical values.
        /// </summary>
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Determines whether the first rational number is greater than the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator >(Rational a, Rational b)
        {
            return a.Value > b.Value;
        }

        /// <summary>
        /// Determines whether the first rational number is less than the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator <(Rational a, Rational b)
        {
            return a.Value < b.Value;
        }

        /// <summary>
        /// Determines whether the first rational number is greater than or equal to the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator >=(Rational a, Rational b)
        {
            return a.Value >= b.Value;
        }

        /// <summary>
        /// Determines whether the first rational number is less than or equal to the second.
        /// Comparison is performed using their decimal representations.
        /// </summary>
        public static bool operator <=(Rational a, Rational b)
        {
            return a.Value <= b.Value;
        }

        #endregion

        #region Equality and Hashing

        /// <summary>
        /// Determines whether this instance is equal to another Rational instance.
        /// </summary>
        public bool Equals(Rational other)
        {
            return this == other;
        }

        /// <summary>
        /// Determines whether this instance is equal to the specified object.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Rational other && this == other;
        }

        /// <summary>
        /// Returns a hash code based on the normalized value
        /// of this rational number.
        /// </summary>
        public override int GetHashCode()
        {
            if (Denominator == 0)
                return HashCode.Combine(Numerator, Denominator);

            long numerator = Numerator;
            long denominator = Denominator;

            // Normalize the sign.
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            // Reduce the fraction.
            long gcd = GCD(
                Math.Abs(numerator),
                denominator
            );

            numerator /= gcd;
            denominator /= gcd;

            return HashCode.Combine(numerator, denominator);
        }

        #endregion

        #region Formatting and Conversion

        /// <summary>
        /// Returns the rational number as a string in numerator/denominator format.
        /// </summary>
        public override string ToString()
        {
            return $"{Numerator}/{_denominator}";
        }

        /// <summary>
        /// Converts this rational number into a Fraction instance.
        /// </summary>
        public readonly Fraction ToFraction()
        {
            return new Fraction(Numerator, _denominator);
        }

        #endregion
    }
}
