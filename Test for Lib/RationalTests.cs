using System;
using System.Collections.Generic;
using MathNumbers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MathAssistant.Tests
{
    [TestClass]
    public class RationalTests
    {
        #region Construction and Properties

        [TestMethod]
        public void Constructor_PreservesNumeratorAndDenominator()
        {
            Rational value = new Rational(2, 4);

            Assert.AreEqual(2, value.Numerator);
            Assert.AreEqual(4, value.Denominator);
        }

        [TestMethod]
        public void Constructor_AllowsNegativeDenominatorWithoutChangingIt()
        {
            Rational value = new Rational(2, -4);

            Assert.AreEqual(2, value.Numerator);
            Assert.AreEqual(-4, value.Denominator);
        }

        [TestMethod]
        public void Constructor_ThrowsWhenDenominatorIsZero()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                _ = new Rational(1, 0);
            });
        }

        [TestMethod]
        public void DenominatorSetter_ThrowsWhenValueIsZero()
        {
            Rational value = new Rational(1, 2);

            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                value.Denominator = 0;
            });
        }

        [TestMethod]
        public void DefaultInstance_RepresentsZeroOverOne()
        {
            Rational value = default(Rational);

            Assert.AreEqual(0, value.Numerator);
            Assert.AreEqual(1, value.Denominator);
            Assert.AreEqual(0m, value.Value);
            Assert.AreEqual(Rational.Zero, value);
            Assert.AreEqual(Rational.Zero.GetHashCode(), value.GetHashCode());
        }

        #endregion

        #region Simplification

        [TestMethod]
        public void Simplified_ReturnsReducedValueWithoutChangingOriginal()
        {
            Rational value = new Rational(2, 4);

            Rational simplified = value.Simplified;

            Assert.AreEqual(1, simplified.Numerator);
            Assert.AreEqual(2, simplified.Denominator);

            // The original instance keeps its supplied components.
            Assert.AreEqual(2, value.Numerator);
            Assert.AreEqual(4, value.Denominator);
        }

        [TestMethod]
        public void Simplified_MovesNegativeDenominatorSignToNumerator()
        {
            Rational value = new Rational(2, -4);

            Rational simplified = value.Simplified;

            Assert.AreEqual(-1, simplified.Numerator);
            Assert.AreEqual(2, simplified.Denominator);

            // Simplification must not mutate the source value.
            Assert.AreEqual(2, value.Numerator);
            Assert.AreEqual(-4, value.Denominator);
        }

        [TestMethod]
        public void Simplified_HandlesNegativeNumeratorAndDenominator()
        {
            Rational value = new Rational(-2, -4);

            Rational simplified = value.Simplified;

            Assert.AreEqual(1, simplified.Numerator);
            Assert.AreEqual(2, simplified.Denominator);
        }

        [TestMethod]
        public void Simplified_ConvertsEveryZeroValueToZeroOverOne()
        {
            Rational value = new Rational(0, -25);

            Rational simplified = value.Simplified;

            Assert.AreEqual(0, simplified.Numerator);
            Assert.AreEqual(1, simplified.Denominator);
        }

        [TestMethod]
        public void Simplified_HandlesIntMinValueBoundary()
        {
            Rational value = new Rational(int.MinValue, -1);

            Rational simplified = value.Simplified;

            // +2147483648 cannot be stored as an Int32 numerator,
            // so the equivalent negative-over-negative representation is retained.
            Assert.AreEqual(int.MinValue, simplified.Numerator);
            Assert.AreEqual(-1, simplified.Denominator);
        }

        #endregion

        #region Addition and Subtraction

        [TestMethod]
        public void Addition_WithEqualDenominators_AddsOnlyNumerators()
        {
            Rational result = new Rational(1, 4) + new Rational(2, 4);

            Assert.AreEqual(3, result.Numerator);
            Assert.AreEqual(4, result.Denominator);
        }

        [TestMethod]
        public void Addition_WithEqualDenominators_DoesNotSimplifyResult()
        {
            Rational result = new Rational(2, 4) + new Rational(2, 4);

            Assert.AreEqual(4, result.Numerator);
            Assert.AreEqual(4, result.Denominator);
        }

        [TestMethod]
        public void Addition_WithDifferentDenominators_UsesCommonDenominator()
        {
            Rational result = new Rational(1, 2) + new Rational(1, 3);

            Assert.AreEqual(5, result.Numerator);
            Assert.AreEqual(6, result.Denominator);
        }

        [TestMethod]
        public void Addition_WithDifferentDenominators_DoesNotSimplifyResult()
        {
            Rational result = new Rational(1, 6) + new Rational(1, 3);

            Assert.AreEqual(9, result.Numerator);
            Assert.AreEqual(18, result.Denominator);
        }

        [TestMethod]
        public void Addition_NormalizesNegativeDenominatorBeforeAdding()
        {
            Rational result = new Rational(2, -4) + new Rational(1, 4);

            Assert.AreEqual(-1, result.Numerator);
            Assert.AreEqual(4, result.Denominator);
        }

        [TestMethod]
        public void Addition_NormalizesTwoNegativeDenominators()
        {
            Rational result = new Rational(1, -2) + new Rational(1, -3);

            Assert.AreEqual(-5, result.Numerator);
            Assert.AreEqual(6, result.Denominator);
        }

        [TestMethod]
        public void Subtraction_UsesNegationAndAdditionWithoutSimplifying()
        {
            Rational result = new Rational(3, 4) - new Rational(1, 4);

            Assert.AreEqual(2, result.Numerator);
            Assert.AreEqual(4, result.Denominator);
        }

        [TestMethod]
        public void Subtraction_NormalizesNegativeDenominatorThroughAddition()
        {
            Rational result = new Rational(3, 4) - new Rational(1, -4);

            Assert.AreEqual(4, result.Numerator);
            Assert.AreEqual(4, result.Denominator);
        }

        #endregion

        #region Multiplication and Division

        [TestMethod]
        public void Multiplication_DoesNotSimplifyResult()
        {
            Rational result = new Rational(2, 4) * new Rational(2, 4);

            Assert.AreEqual(4, result.Numerator);
            Assert.AreEqual(16, result.Denominator);
        }

        [TestMethod]
        public void Division_DoesNotSimplifyResult()
        {
            Rational result = new Rational(2, 3) / new Rational(4, 5);

            Assert.AreEqual(10, result.Numerator);
            Assert.AreEqual(12, result.Denominator);
        }

        [TestMethod]
        public void Division_ByZeroRational_Throws()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                _ = new Rational(1, 2) / Rational.Zero;
            });
        }

        [TestMethod]
        public void Reciprocal_OfZero_Throws()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                _ = Rational.Zero.Reciprocal;
            });
        }

        #endregion

        #region Comparison and Equality

        [TestMethod]
        public void Equality_TreatsEquivalentRepresentationsAsEqual()
        {
            Rational first = new Rational(1, 2);
            Rational second = new Rational(2, 4);

            Assert.IsTrue(first == second);
            Assert.IsFalse(first != second);
            Assert.IsTrue(first.Equals(second));
            Assert.IsTrue(first.Equals((object)second));
        }

        [TestMethod]
        public void Equality_HandlesNegativeDenominators()
        {
            Assert.IsTrue(
                new Rational(2, -4) == new Rational(-1, 2)
            );

            Assert.IsTrue(
                new Rational(-2, -4) == new Rational(1, 2)
            );
        }

        [TestMethod]
        public void RelationalOperators_HandleNegativeDenominators()
        {
            Rational negativeHalf = new Rational(1, -2);
            Rational positiveThird = new Rational(1, 3);
            Rational positiveHalf = new Rational(-1, -2);

            Assert.IsTrue(negativeHalf < positiveThird);
            Assert.IsTrue(positiveHalf > positiveThird);
            Assert.IsTrue(negativeHalf <= new Rational(-2, 4));
            Assert.IsTrue(positiveHalf >= new Rational(2, 4));
        }

        [TestMethod]
        public void Comparison_HandlesIntMinValueNegativeDenominatorBoundary()
        {
            Rational value = new Rational(int.MinValue, -1);
            Rational maximumInt = new Rational(int.MaxValue, 1);

            Assert.IsTrue(value > maximumInt);
        }

        [TestMethod]
        public void GetHashCode_ProducesSameHashForEquivalentValues()
        {
            Rational first = new Rational(1, 2);
            Rational second = new Rational(2, 4);
            Rational third = new Rational(-3, -6);

            Assert.AreEqual(first.GetHashCode(), second.GetHashCode());
            Assert.AreEqual(first.GetHashCode(), third.GetHashCode());
            Assert.AreEqual(second.GetHashCode(), third.GetHashCode());
        }

        [TestMethod]
        public void HashSet_DoesNotStoreEquivalentValuesTwice()
        {
            HashSet<Rational> values = new HashSet<Rational>
            {
                new Rational(1, 2),
                new Rational(2, 4),
                new Rational(3, 6)
            };

            Assert.AreEqual(1, values.Count);
        }

        #endregion

        #region Conversion and Formatting

        [TestMethod]
        public void FromFloat_PreservesGeneratedScaleWithoutSimplifying()
        {
            Rational value = Rational.FromFloat(0.5f, 4);

            Assert.AreEqual(5000, value.Numerator);
            Assert.AreEqual(10000, value.Denominator);
        }

        [TestMethod]
        public void DecimalToFraction_PreservesDecimalScaleWithoutSimplifying()
        {
            Rational value = Rational.DecimalToFraction(1.25m);

            Assert.AreEqual(125, value.Numerator);
            Assert.AreEqual(100, value.Denominator);
        }

        [TestMethod]
        public void ToString_DisplaysOriginalComponents()
        {
            Rational value = new Rational(2, 4);

            Assert.AreEqual("2/4", value.ToString());
        }

        [TestMethod]
        public void ToFraction_PreservesOriginalComponents()
        {
            Rational value = new Rational(2, 4);

            Fraction fraction = value.ToFraction();

            Assert.AreEqual(2m, fraction.Numerator);
            Assert.AreEqual(4m, fraction.Denominator);
        }

        #endregion

        #region Overflow Behavior

        [TestMethod]
        public void UnaryNegation_ThrowsWhenNumeratorIsIntMinValue()
        {
            Rational value = new Rational(int.MinValue, 1);

            Assert.ThrowsExactly<OverflowException>(() =>
            {
                _ = -value;
            });
        }

        [TestMethod]
        public void Multiplication_ThrowsWhenResultCannotFitInInt32()
        {
            Rational first = new Rational(int.MaxValue, 1);
            Rational second = new Rational(2, 1);

            Assert.ThrowsExactly<OverflowException>(() =>
            {
                _ = first * second;
            });
        }

        [TestMethod]
        public void Addition_ThrowsWhenCommonDenominatorCannotFitInInt32()
        {
            Rational first = new Rational(1, 50000);
            Rational second = new Rational(1, 50001);

            Assert.ThrowsExactly<OverflowException>(() =>
            {
                _ = first + second;
            });
        }

        #endregion
    }
}
