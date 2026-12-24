
using System;

namespace MathNumbers
{
    /// <summary>
    /// Represents a rational number as a ratio of two integers.
    /// Values created through the constructor are automatically simplified.
    /// Changes made through the properties are not automatically simplified.
    /// A default instance represents zero (0/1).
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
        ///
        /// A zero denominator is not allowed.
        /// If the backing field is zero, the getter returns one.
        /// This allows a default-initialized instance to represent zero (0/1).
        /// Negative denominator values are allowed.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when attempting to set the denominator to zero.
        /// </exception>
        public int Denominator
        {
            readonly get => _denominator == 0 ? 1 : _denominator;

            set
            {
                if (value == 0)
                    throw new DivideByZeroException(
                        "A zero denominator is undefined.");

                _denominator = value;
            }
        }

        /// <summary>
        /// Gets the decimal representation of this rational number.
        /// </summary>
        public readonly decimal Value =>
            (decimal)Numerator / Denominator;

        /// <summary>
        /// Gets the reciprocal of this rational number.
        /// </summary>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the numerator is zero.
        /// </exception>
        public readonly Rational Reciprocal
        {
            get
            {
                if (Numerator == 0)
                    throw new DivideByZeroException(
                        "A zero rational number has no reciprocal.");

                return new Rational(Denominator, Numerator);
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
        /// Initializes a new rational number using the specified
        /// numerator and denominator.
        /// The resulting rational number is simplified and its
        /// denominator is normalized to be positive.
        /// </summary>
        /// <param name="numerator">The numerator.</param>
        /// <param name="denominator">The denominator.</param>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Thrown when the normalized numerator or denominator
        /// cannot be represented by Int32.
        /// </exception>
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException(
                    "A zero denominator is undefined.");

            // Use long to safely normalize Int32 boundary values.
            long normalizedNumerator = numerator;
            long normalizedDenominator = denominator;

            // Normalize the sign so that the denominator is positive.
            if (normalizedDenominator < 0)
            {
                normalizedNumerator = -normalizedNumerator;
                normalizedDenominator = -normalizedDenominator;
            }

            // Reduce the rational number using the GCD.
            long gcd = GCD(
                Math.Abs(normalizedNumerator),
                normalizedDenominator
            );

            normalizedNumerator /= gcd;
            normalizedDenominator /= gcd;

            // Convert the normalized components back to Int32.
            Numerator = checked((int)normalizedNumerator);
            _denominator = checked((int)normalizedDenominator);
        }

        #endregion

        #region Conversion Methods

        /// <summary>
        /// Converts a floating-point number into a rational number
        /// by rounding it to the specified number of decimal places.
        /// </summary>
        /// <param name="number">The floating-point number.</param>
        /// <param name="decimalPlaces">
        /// The number of decimal places to preserve. Must be between 0 and 9.
        /// </param>
        /// <returns>A simplified rational approximation.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the input is NaN, Infinity, or decimalPlaces
        /// is outside the supported range.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Thrown when conversion exceeds the supported numeric range.
        /// </exception>
        public static Rational FromFloat(
            float number,
            int decimalPlaces = 4)
        {
            if (float.IsNaN(number) || float.IsInfinity(number))
                throw new ArgumentOutOfRangeException(nameof(number));

            if (decimalPlaces < 0 || decimalPlaces > 9)
                throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

            // Calculate 10 raised to the power of decimalPlaces.
            decimal multiplier = 1m;

            for (int i = 0; i < decimalPlaces; i++)
                multiplier *= 10m;

            // Round the input before constructing the integer ratio.
            decimal rounded = Math.Round(
                (decimal)number,
                decimalPlaces,
                MidpointRounding.AwayFromZero
            );

            int numerator = checked((int)(rounded * multiplier));
            int denominator = checked((int)multiplier);

            return new Rational(numerator, denominator);
        }

        /// <summary>
        /// Converts a decimal number into a rational number
        /// by extracting its stored decimal scale.
        /// </summary>
        /// <param name="number">The decimal number.</param>
        /// <returns>A simplified rational representation.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when the resulting numerator or denominator
        /// exceeds the range of Int32.
        /// </exception>
        public static Rational DecimalToFraction(decimal number)
        {
            // Extract the internal 32-bit representation of decimal.
            int[] bits = decimal.GetBits(number);

            // The scale is stored in bits 16 through 23 of the flags word.
            int decimalPlaces = (bits[3] >> 16) & 0xFF;

            // Construct the denominator as 10^decimalPlaces.
            int denominator = 1;

            for (int i = 0; i < decimalPlaces; i++)
                denominator = checked(denominator * 10);

            decimal numerator = number * denominator;

            return new Rational(
                checked((int)numerator),
                denominator
            );
        }

        #endregion

        #region Private Helper Methods

        /// <summary>
        /// Calculates the greatest common divisor (GCD)
        /// of two non-negative long integers
        /// using the Euclidean algorithm.
        /// </summary>
        /// <param name="a">The first non-negative integer.</param>
        /// <param name="b">The second non-negative integer.</param>
        /// <returns>The greatest common divisor.</returns>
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

        /// <summary>
        /// Gets the normalized numerator and denominator
        /// of a rational number.
        ///
        /// The denominator is always positive and the components
        /// are reduced to their simplest form.
        /// </summary>
        private static void GetNormalizedComponents(
            Rational value,
            out long numerator,
            out long denominator)
        {
            numerator = value.Numerator;
            denominator = value.Denominator;

            // Normalize the sign.
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            // Reduce the rational number.
            long gcd = GCD(
                Math.Abs(numerator),
                denominator
            );

            numerator /= gcd;
            denominator /= gcd;
        }

        /// <summary>
        /// Compares two rational numbers using exact integer arithmetic.
        /// </summary>
        /// <returns>
        /// A negative value if a is smaller than b,
        /// zero if they are equal,
        /// and a positive value if a is greater than b.
        /// </returns>
        private static int Compare(Rational a, Rational b)
        {
            GetNormalizedComponents(
                a,
                out long numeratorA,
                out long denominatorA
            );

            GetNormalizedComponents(
                b,
                out long numeratorB,
                out long denominatorB
            );

            // Cross multiplication using Int64.
            long left = checked(numeratorA * denominatorB);
            long right = checked(numeratorB * denominatorA);

            return left.CompareTo(right);
        }

        #endregion

        #region Operator Overloads

        /// <summary>
        /// Multiplies two rational numbers.
        /// The resulting rational number is simplified by the constructor.
        /// </summary>
        public static Rational operator *(Rational a, Rational b)
        {
            // Use Int64 for intermediate calculations.
            long numerator = (long)a.Numerator * b.Numerator;
            long denominator = (long)a.Denominator * b.Denominator;

            return new Rational(
                checked((int)numerator),
                checked((int)denominator)
            );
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
        /// The resulting rational number is simplified by the constructor.
        /// </summary>
        public static Rational operator +(Rational a, Rational b)
        {
            long numerator = checked(
                (long)a.Numerator * b.Denominator +
                (long)b.Numerator * a.Denominator
            );

            long denominator =
                (long)a.Denominator * b.Denominator;

            return new Rational(
                checked((int)numerator),
                checked((int)denominator)
            );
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
            return new Rational(
                checked(-a.Numerator),
                a.Denominator
            );
        }

        /// <summary>
        /// Increments a rational number by adding one.
        /// </summary>
        public static Rational operator ++(Rational value)
        {
            return new Rational(
                checked(value.Numerator + value.Denominator),
                value.Denominator
            );
        }

        /// <summary>
        /// Decrements a rational number by subtracting one.
        /// </summary>
        public static Rational operator --(Rational value)
        {
            return new Rational(
                checked(value.Numerator - value.Denominator),
                value.Denominator
            );
        }

        /// <summary>
        /// Determines whether two rational numbers
        /// represent the same mathematical value.
        /// </summary>
        /// <remarks>
        /// Comparison uses exact integer arithmetic
        /// and does not convert values to decimal.
        /// Default instances are interpreted as zero (0/1).
        /// </remarks>
        public static bool operator ==(Rational a, Rational b)
        {
            return Compare(a, b) == 0;
        }

        /// <summary>
        /// Determines whether two rational numbers
        /// represent different mathematical values.
        /// </summary>
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Determines whether the first rational number
        /// is greater than the second.
        /// </summary>
        public static bool operator >(Rational a, Rational b)
        {
            return Compare(a, b) > 0;
        }

        /// <summary>
        /// Determines whether the first rational number
        /// is less than the second.
        /// </summary>
        public static bool operator <(Rational a, Rational b)
        {
            return Compare(a, b) < 0;
        }

        /// <summary>
        /// Determines whether the first rational number
        /// is greater than or equal to the second.
        /// </summary>
        public static bool operator >=(Rational a, Rational b)
        {
            return Compare(a, b) >= 0;
        }

        /// <summary>
        /// Determines whether the first rational number
        /// is less than or equal to the second.
        /// </summary>
        public static bool operator <=(Rational a, Rational b)
        {
            return Compare(a, b) <= 0;
        }

        #endregion

        #region Equality and Hashing

        /// <summary>
        /// Determines whether this instance is equal
        /// to another Rational instance.
        /// </summary>
        public bool Equals(Rational other)
        {
            return this == other;
        }

        /// <summary>
        /// Determines whether this instance is equal
        /// to the specified object.
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Rational other && this == other;
        }

        /// <summary>
        /// Returns a hash code based on the normalized
        /// mathematical value of this rational number.
        ///
        /// Equal rational numbers always produce the same hash code.
        /// </summary>
        public override int GetHashCode()
        {
            GetNormalizedComponents(
                this,
                out long numerator,
                out long denominator
            );

            return HashCode.Combine(numerator, denominator);
        }

        #endregion

        #region Formatting and Conversion

        /// <summary>
        /// Returns the rational number in numerator/denominator format.
        /// </summary>
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        /// <summary>
        /// Converts this rational number into a Fraction instance.
        /// </summary>
        public readonly Fraction ToFraction()
        {
            return new Fraction(Numerator, Denominator);
        }

        #endregion
    }
}
