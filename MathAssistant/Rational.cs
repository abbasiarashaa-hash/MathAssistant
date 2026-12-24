using System;

namespace MathNumbers
{
    /// <summary>
    /// Represents a rational number as a ratio of two integers.
    /// The original numerator and denominator are preserved by constructors
    /// and arithmetic operators; they are not automatically simplified.
    /// The Simplified property returns a new simplified representation.
    /// A default instance represents zero (0/1).
    /// </summary>
    [Serializable]
    public struct Rational : IEquatable<Rational>
    {
        #region Properties

        /// <summary>
        /// Gets or sets the numerator of this rational number.
        /// </summary>
        public int Numerator { get; set; }

        private int _denominator;

        /// <summary>
        /// Gets or sets the denominator of this rational number.
        /// A zero denominator is not allowed.
        /// If the backing field is zero, the getter returns one so that
        /// a default-initialized instance represents zero (0/1).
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
        /// Gets the reciprocal of this rational number by swapping
        /// its numerator and denominator.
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

        /// <summary>
        /// Gets a new rational number representing the same value
        /// in its simplified form. This instance is not modified.
        /// The denominator is made positive when the resulting numerator
        /// and denominator can both be represented by Int32.
        /// </summary>
        public readonly Rational Simplified
        {
            get
            {
                long numerator = Numerator;
                long denominator = Denominator;

                // Every zero rational number has the canonical form 0/1.
                if (numerator == 0)
                    return new Rational(0, 1);

                // Divide both components by their greatest common divisor.
                long gcd = GCD(
                    Math.Abs(numerator),
                    Math.Abs(denominator)
                );

                numerator /= gcd;
                denominator /= gcd;

                // Move a negative sign to the numerator when possible.
                // Int32.MinValue has no positive counterpart in Int32.
                if (denominator < 0 &&
                    numerator != int.MinValue &&
                    denominator != int.MinValue)
                {
                    numerator = -numerator;
                    denominator = -denominator;
                }

                return new Rational(
                    checked((int)numerator),
                    checked((int)denominator)
                );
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
        /// Initializes a rational number with the specified numerator
        /// and denominator. The supplied values are preserved without
        /// automatic simplification.
        /// </summary>
        /// <param name="numerator">The numerator.</param>
        /// <param name="denominator">The denominator.</param>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the denominator is zero.
        /// </exception>
        public Rational(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new DivideByZeroException(
                    "A zero denominator is undefined.");

            Numerator = numerator;
            _denominator = denominator;
        }

        #endregion

        #region Conversion Methods

        /// <summary>
        /// Converts a floating-point number into a rational number
        /// by rounding it to the specified number of decimal places.
        /// The resulting numerator and denominator are not simplified.
        /// </summary>
        /// <param name="number">The floating-point number to convert.</param>
        /// <param name="decimalPlaces">
        /// The number of decimal places to preserve. Must be between 0 and 9.
        /// </param>
        /// <returns>A rational approximation of the input number.</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the input is NaN or Infinity, or when decimalPlaces
        /// is outside the supported range.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Thrown when the converted numerator cannot be represented by Int32.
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
        /// Converts a decimal number into a rational number by extracting
        /// the scale stored in the decimal value. The resulting fraction
        /// is not automatically simplified.
        /// </summary>
        /// <param name="number">The decimal number to convert.</param>
        /// <returns>A rational representation of the decimal number.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when the numerator or denominator exceeds the Int32 range.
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
        /// Calculates the greatest common divisor (GCD) of two
        /// non-negative Int64 values using the Euclidean algorithm.
        /// </summary>
        /// <param name="a">The first non-negative integer.</param>
        /// <param name="b">The second non-negative integer.</param>
        /// <returns>The greatest common divisor of the two values.</returns>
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
        /// Compares two rational numbers using their simplified forms
        /// and exact integer arithmetic.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>
        /// A negative value if a is smaller than b, zero if they are equal,
        /// or a positive value if a is greater than b.
        /// </returns>
        private static int Compare(Rational a, Rational b)
        {
            Rational simplifiedA = a.Simplified;
            Rational simplifiedB = b.Simplified;

            // Cross multiplication using Int64 avoids decimal precision loss.
            long left =
                (long)simplifiedA.Numerator * simplifiedB.Denominator;

            long right =
                (long)simplifiedB.Numerator * simplifiedA.Denominator;

            int comparison = left.CompareTo(right);

            // Cross multiplication reverses order when only one denominator is negative.
            if ((simplifiedA.Denominator < 0) !=
                (simplifiedB.Denominator < 0))
            {
                comparison = -comparison;
            }

            return comparison;
        }

        /// <summary>
        /// Copies the components of a rational number into Int64 values
        /// and moves a negative denominator sign to the numerator.
        /// No simplification is performed.
        /// </summary>
        /// <param name="value">The rational number to inspect.</param>
        /// <param name="numerator">Receives the sign-normalized numerator.</param>
        /// <param name="denominator">Receives the positive denominator.</param>
        private static void GetSignNormalizedComponents(
            Rational value,
            out long numerator,
            out long denominator)
        {
            numerator = value.Numerator;
            denominator = value.Denominator;

            // Move the negative sign from the denominator to the numerator.
            // Int64 safely represents the negation of every Int32 value.
            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }
        }

        #endregion

        #region Operator Overloads

        /// <summary>
        /// Multiplies two rational numbers by multiplying their numerators
        /// and denominators. The result is not automatically simplified.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>The product of the two rational numbers.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when either result component cannot be represented by Int32.
        /// </exception>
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
        /// Divides one rational number by another by multiplying the first
        /// number by the reciprocal of the second. The result is not simplified.
        /// </summary>
        /// <param name="a">The dividend.</param>
        /// <param name="b">The divisor.</param>
        /// <returns>The quotient of the two rational numbers.</returns>
        /// <exception cref="DivideByZeroException">
        /// Thrown when the divisor represents zero.
        /// </exception>
        /// <exception cref="OverflowException">
        /// Thrown when a result component cannot be represented by Int32.
        /// </exception>
        public static Rational operator /(Rational a, Rational b)
        {
            if (b.Numerator == 0)
                throw new DivideByZeroException(
                    "A rational number cannot be divided by zero.");

            return a * b.Reciprocal;
        }

        /// <summary>
        /// Adds two rational numbers. If their denominators are equal,
        /// only the numerators are added. Otherwise, a common denominator
        /// is formed by multiplying the denominators. Negative denominator
        /// signs are normalized before addition. The result is not simplified.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>The sum of the two rational numbers.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when a result component cannot be represented by Int32.
        /// </exception>
        public static Rational operator +(Rational a, Rational b)
        {
            GetSignNormalizedComponents(
                a,
                out long numeratorA,
                out long denominatorA
            );

            GetSignNormalizedComponents(
                b,
                out long numeratorB,
                out long denominatorB
            );

            long numerator;
            long denominator;

            // Equal denominators need no cross multiplication.
            if (denominatorA == denominatorB)
            {
                numerator = checked(numeratorA + numeratorB);
                denominator = denominatorA;
            }
            else
            {
                // Use the product of the denominators as a common denominator.
                long left = checked(numeratorA * denominatorB);
                long right = checked(numeratorB * denominatorA);

                numerator = checked(left + right);
                denominator = checked(denominatorA * denominatorB);
            }

            return new Rational(
                checked((int)numerator),
                checked((int)denominator)
            );
        }

        /// <summary>
        /// Subtracts the second rational number from the first by adding
        /// the negation of the second number. The result is not simplified.
        /// </summary>
        /// <param name="a">The rational number to subtract from.</param>
        /// <param name="b">The rational number to subtract.</param>
        /// <returns>The difference between the two rational numbers.</returns>
        public static Rational operator -(Rational a, Rational b)
        {
            return a + (-b);
        }

        /// <summary>
        /// Negates a rational number by changing the sign of its numerator.
        /// The denominator is preserved.
        /// </summary>
        /// <param name="value">The rational number to negate.</param>
        /// <returns>The negated rational number.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when the negated numerator cannot be represented by Int32.
        /// </exception>
        public static Rational operator -(Rational value)
        {
            return new Rational(
                checked(-value.Numerator),
                value.Denominator
            );
        }

        /// <summary>
        /// Increments a rational number by adding one to its value.
        /// The result is not automatically simplified.
        /// </summary>
        /// <param name="value">The rational number to increment.</param>
        /// <returns>The incremented rational number.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when the resulting numerator cannot be represented by Int32.
        /// </exception>
        public static Rational operator ++(Rational value)
        {
            return new Rational(
                checked(value.Numerator + value.Denominator),
                value.Denominator
            );
        }

        /// <summary>
        /// Decrements a rational number by subtracting one from its value.
        /// The result is not automatically simplified.
        /// </summary>
        /// <param name="value">The rational number to decrement.</param>
        /// <returns>The decremented rational number.</returns>
        /// <exception cref="OverflowException">
        /// Thrown when the resulting numerator cannot be represented by Int32.
        /// </exception>
        public static Rational operator --(Rational value)
        {
            return new Rational(
                checked(value.Numerator - value.Denominator),
                value.Denominator
            );
        }

        /// <summary>
        /// Determines whether two rational numbers represent the same value.
        /// Comparison is based on their simplified representations.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>True when the two rational numbers are equal.</returns>
        public static bool operator ==(Rational a, Rational b)
        {
            return Compare(a, b) == 0;
        }

        /// <summary>
        /// Determines whether two rational numbers represent different values.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>True when the two rational numbers are not equal.</returns>
        public static bool operator !=(Rational a, Rational b)
        {
            return !(a == b);
        }

        /// <summary>
        /// Determines whether the first rational number is greater than the second.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>True when a is greater than b.</returns>
        public static bool operator >(Rational a, Rational b)
        {
            return Compare(a, b) > 0;
        }

        /// <summary>
        /// Determines whether the first rational number is less than the second.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>True when a is less than b.</returns>
        public static bool operator <(Rational a, Rational b)
        {
            return Compare(a, b) < 0;
        }

        /// <summary>
        /// Determines whether the first rational number is greater than
        /// or equal to the second.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>True when a is greater than or equal to b.</returns>
        public static bool operator >=(Rational a, Rational b)
        {
            return Compare(a, b) >= 0;
        }

        /// <summary>
        /// Determines whether the first rational number is less than
        /// or equal to the second.
        /// </summary>
        /// <param name="a">The first rational number.</param>
        /// <param name="b">The second rational number.</param>
        /// <returns>True when a is less than or equal to b.</returns>
        public static bool operator <=(Rational a, Rational b)
        {
            return Compare(a, b) <= 0;
        }

        #endregion

        #region Equality and Hashing

        /// <summary>
        /// Determines whether this instance is equal to another Rational instance.
        /// </summary>
        /// <param name="other">The Rational value to compare with this instance.</param>
        /// <returns>True when both instances represent the same value.</returns>
        public bool Equals(Rational other)
        {
            return this == other;
        }

        /// <summary>
        /// Determines whether this instance is equal to the specified object.
        /// </summary>
        /// <param name="obj">The object to compare with this instance.</param>
        /// <returns>True when obj is a Rational with the same value.</returns>
        public override bool Equals(object? obj)
        {
            return obj is Rational other && this == other;
        }

        /// <summary>
        /// Returns a hash code based on this rational number's simplified value.
        /// Equal rational numbers produce the same hash code.
        /// </summary>
        /// <returns>The hash code for this rational number.</returns>
        public override int GetHashCode()
        {
            Rational simplified = Simplified;

            return HashCode.Combine(
                simplified.Numerator,
                simplified.Denominator
            );
        }

        #endregion

        #region Formatting and Conversion

        /// <summary>
        /// Returns this rational number in numerator/denominator format.
        /// The original components are displayed without simplification.
        /// </summary>
        /// <returns>A string in numerator/denominator format.</returns>
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }

        /// <summary>
        /// Converts this rational number into a Fraction instance.
        /// The numerator and denominator are preserved without simplification.
        /// </summary>
        /// <returns>A Fraction representing the same value.</returns>
        public readonly Fraction ToFraction()
        {
            return new Fraction(Numerator, Denominator);
        }

        #endregion
    }
}
