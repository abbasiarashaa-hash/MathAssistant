
using System;
using System.Collections.Generic;
using MathNumbers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MathNumbers.Tests
{
    [TestClass]
    public class FractionTests
    {
        #region Helper Methods

        private static void AssertFraction(
            decimal expectedNumerator,
            decimal expectedDenominator,
            Fraction actual)
        {
            Assert.AreEqual(expectedNumerator, actual.Numerator);
            Assert.AreEqual(expectedDenominator, actual.Denominator);
        }

        #endregion

        #region Default Value Tests

        [TestMethod]
        public void DefaultFraction_HasDenominatorOne()
        {
            Fraction value = default;

            Assert.AreEqual(1m, value.Denominator);
        }

        [TestMethod]
        public void DefaultFraction_RepresentsZero()
        {
            Fraction value = default;

            Assert.AreEqual(0m, value.Numerator);
            Assert.AreEqual(0m, value.Value);
            Assert.IsTrue(value == Fraction.Zero);
        }

        [TestMethod]
        public void DefaultFraction_HasSameHashCodeAsZero()
        {
            Fraction value = default;

            Assert.AreEqual(
                Fraction.Zero.GetHashCode(),
                value.GetHashCode()
            );
        }

        [TestMethod]
        public void DefaultFraction_ToStringReturnsZeroOverOne()
        {
            Fraction value = default;

            Assert.AreEqual("0/1", value.ToString());
        }

        #endregion

        #region Constructor Tests

        [TestMethod]
        public void Constructor_PreservesOriginalComponents()
        {
            Fraction value = new Fraction(2m, 4m);

            AssertFraction(2m, 4m, value);
        }

        [TestMethod]
        public void Constructor_AllowsNegativeDenominator()
        {
            Fraction value = new Fraction(2m, -4m);

            AssertFraction(2m, -4m, value);
        }

        [TestMethod]
        public void Constructor_ThrowsWhenDenominatorIsZero()
        {
            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                _ = new Fraction(1m, 0m);
            });
        }

        [TestMethod]
        public void DenominatorSetter_ThrowsWhenAssignedZero()
        {
            Fraction value = new Fraction(1m, 2m);

            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                value.Denominator = 0m;
            });
        }

        [TestMethod]
        public void FloatConstructor_ConvertsNumeratorToDecimal()
        {
            Fraction value = new Fraction(1.5f, 2);

            AssertFraction(1.5m, 2m, value);
        }

        [TestMethod]
        public void FloatConstructor_RejectsNaN()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                _ = new Fraction(float.NaN, 1);
            });
        }

        [TestMethod]
        public void FloatConstructor_RejectsInfinity()
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            {
                _ = new Fraction(float.PositiveInfinity, 1);
            });
        }

        #endregion

        #region Property Tests

        [TestMethod]
        public void Value_ReturnsCorrectDecimalValue()
        {
            Fraction value = new Fraction(1m, 4m);

            Assert.AreEqual(0.25m, value.Value);
        }

        [TestMethod]
        public void Reciprocal_SwapsNumeratorAndDenominator()
        {
            Fraction value = new Fraction(2m, 4m);

            Fraction reciprocal = value.Reciprocal;

            AssertFraction(4m, 2m, reciprocal);
        }

        [TestMethod]
        public void Reciprocal_ThrowsForZeroFraction()
        {
            Fraction value = Fraction.Zero;

            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                _ = value.Reciprocal;
            });
        }

        #endregion

        #region Simplification Tests

        [TestMethod]
        public void Simplified_ReducesFraction()
        {
            Fraction value = new Fraction(2m, 4m);

            Fraction simplified = value.Simplified;

            AssertFraction(1m, 2m, simplified);
        }

        [TestMethod]
        public void Simplified_NormalizesNegativeDenominator()
        {
            Fraction value = new Fraction(2m, -4m);

            Fraction simplified = value.Simplified;

            AssertFraction(-1m, 2m, simplified);
        }

        [TestMethod]
        public void Simplified_HandlesNegativeNumerator()
        {
            Fraction value = new Fraction(-2m, 4m);

            Fraction simplified = value.Simplified;

            AssertFraction(-1m, 2m, simplified);
        }

        [TestMethod]
        public void Simplified_ZeroReturnsZeroOverOne()
        {
            Fraction value = new Fraction(0m, 5m);

            Fraction simplified = value.Simplified;

            AssertFraction(0m, 1m, simplified);
        }

        [TestMethod]
        public void Simplified_DoesNotModifyOriginalFraction()
        {
            Fraction value = new Fraction(2m, 4m);

            Fraction simplified = value.Simplified;

            AssertFraction(2m, 4m, value);
            AssertFraction(1m, 2m, simplified);
        }

        #endregion

        #region Addition Tests

        [TestMethod]
        public void Addition_WithEqualDenominators_AddsNumerators()
        {
            Fraction a = new Fraction(1m, 4m);
            Fraction b = new Fraction(2m, 4m);

            Fraction result = a + b;

            AssertFraction(3m, 4m, result);
        }

        [TestMethod]
        public void Addition_WithDifferentDenominators_UsesCommonDenominator()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(1m, 4m);

            Fraction result = a + b;

            AssertFraction(6m, 8m, result);
        }

        [TestMethod]
        public void Addition_NormalizesNegativeDenominator()
        {
            Fraction a = new Fraction(2m, -4m);
            Fraction b = new Fraction(1m, 4m);

            Fraction result = a + b;

            AssertFraction(-1m, 4m, result);
        }

        [TestMethod]
        public void Addition_WithTwoNegativeDenominators()
        {
            Fraction a = new Fraction(1m, -2m);
            Fraction b = new Fraction(1m, -2m);

            Fraction result = a + b;

            AssertFraction(-2m, 2m, result);
        }

        [TestMethod]
        public void Addition_DoesNotSimplifyResult()
        {
            Fraction a = new Fraction(1m, 4m);
            Fraction b = new Fraction(1m, 4m);

            Fraction result = a + b;

            AssertFraction(2m, 4m, result);
        }

        #endregion

        #region Subtraction Tests

        [TestMethod]
        public void Subtraction_UsesAdditionAndNegation()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(1m, 4m);

            Fraction result = a - b;

            AssertFraction(2m, 8m, result);
        }

        [TestMethod]
        public void Subtraction_WithEqualDenominators()
        {
            Fraction a = new Fraction(3m, 4m);
            Fraction b = new Fraction(1m, 4m);

            Fraction result = a - b;

            AssertFraction(2m, 4m, result);
        }

        [TestMethod]
        public void UnaryNegation_ChangesNumeratorSign()
        {
            Fraction value = new Fraction(2m, 4m);

            Fraction result = -value;

            AssertFraction(-2m, 4m, result);
        }

        #endregion

        #region Multiplication Tests

        [TestMethod]
        public void Multiplication_MultipliesComponents()
        {
            Fraction a = new Fraction(2m, 4m);
            Fraction b = new Fraction(2m, 4m);

            Fraction result = a * b;

            AssertFraction(4m, 16m, result);
        }

        [TestMethod]
        public void Multiplication_DoesNotSimplifyResult()
        {
            Fraction a = new Fraction(2m, 4m);
            Fraction b = new Fraction(2m, 4m);

            Fraction result = a * b;

            AssertFraction(4m, 16m, result);
        }

        #endregion

        #region Division Tests

        [TestMethod]
        public void Division_MultipliesByReciprocal()
        {
            Fraction a = new Fraction(2m, 4m);
            Fraction b = new Fraction(2m, 4m);

            Fraction result = a / b;

            AssertFraction(8m, 8m, result);
        }

        [TestMethod]
        public void Division_ByZeroFraction_ThrowsException()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = Fraction.Zero;

            Assert.ThrowsExactly<DivideByZeroException>(() =>
            {
                _ = a / b;
            });
        }

        #endregion

        #region Increment and Decrement Tests

        [TestMethod]
        public void Increment_AddsOneWithoutChangingDenominator()
        {
            Fraction value = new Fraction(2m, 4m);

            value++;

            AssertFraction(6m, 4m, value);
        }

        [TestMethod]
        public void Decrement_SubtractsOneWithoutChangingDenominator()
        {
            Fraction value = new Fraction(2m, 4m);

            value--;

            AssertFraction(-2m, 4m, value);
        }

        #endregion

        #region Comparison Tests

        [TestMethod]
        public void Equality_EquivalentFractionsAreEqual()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(2m, 4m);

            Assert.IsTrue(a == b);
        }

        [TestMethod]
        public void Inequality_DifferentFractionsAreNotEqual()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(1m, 3m);

            Assert.IsTrue(a != b);
        }

        [TestMethod]
        public void LessThan_ComparesFractionValues()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(2m, 3m);

            Assert.IsTrue(a < b);
        }

        [TestMethod]
        public void GreaterThan_ComparesFractionValues()
        {
            Fraction a = new Fraction(2m, 3m);
            Fraction b = new Fraction(1m, 2m);

            Assert.IsTrue(a > b);
        }

        [TestMethod]
        public void LessThanOrEqual_WorksForEqualFractions()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(2m, 4m);

            Assert.IsTrue(a <= b);
        }

        [TestMethod]
        public void GreaterThanOrEqual_WorksForEqualFractions()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(2m, 4m);

            Assert.IsTrue(a >= b);
        }

        [TestMethod]
        public void Comparison_HandlesNegativeDenominators()
        {
            Fraction a = new Fraction(1m, -2m);
            Fraction b = new Fraction(-1m, 3m);

            Assert.IsTrue(a < b);
        }

        #endregion

        #region Equality and Hashing Tests

        [TestMethod]
        public void Equals_EquivalentFractionsAreEqual()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(2m, 4m);

            Assert.IsTrue(a.Equals(b));
            Assert.IsTrue(a.Equals((object)b));
        }

        [TestMethod]
        public void GetHashCode_EquivalentFractionsHaveSameHashCode()
        {
            Fraction a = new Fraction(1m, 2m);
            Fraction b = new Fraction(2m, 4m);

            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }

        [TestMethod]
        public void HashSet_DoesNotAddEquivalentFractionsTwice()
        {
            HashSet<Fraction> fractions = [new Fraction(1m, 2m), new Fraction(2m, 4m)];

            Assert.AreEqual(1, fractions.Count);
        }

        #endregion

        #region Conversion Tests

        [TestMethod]
        public void DecimalConversion_CreatesFractionWithDenominatorOne()
        {
            Fraction value = 2.5m;

            AssertFraction(2.5m, 1m, value);
        }

        [TestMethod]
        public void RationalConversion_PreservesComponents()
        {
            Rational rational = new Rational(2, 4);

            Fraction value = rational;

            AssertFraction(2m, 4m, value);
        }

        #endregion

        #region Formatting Tests

        [TestMethod]
        public void ToString_ReturnsNumeratorAndDenominator()
        {
            Fraction value = new Fraction(2m, 4m);

            Assert.AreEqual("2/4", value.ToString());
        }

        #endregion
    }
}
