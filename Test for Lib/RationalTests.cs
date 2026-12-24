using MathNumbers;

namespace MathAssistant.Tests
{
    [TestClass]
    public class RationalTests
    {
        [TestMethod]
        public void EquivalentRationals_AreEqual()
        {
            Rational a = new Rational(1, 2);

            Rational b = new Rational(1, 2);
            b.Numerator = 2;
            b.Denominator = 4;

            Assert.IsTrue(a == b);
            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }

        [TestMethod]
        public void DifferentRationals_AreNotEqual()
        {
            Rational a = new Rational(1, 2);
            Rational b = new Rational(1, 3);

            Assert.IsFalse(a == b);
            Assert.IsTrue(a != b);
        }

        [TestMethod]
        public void HashSet_DoesNotAddEquivalentRationalsTwice()
        {
            Rational a = new Rational(1, 2);

            Rational b = new Rational(1, 2);
            b.Numerator = 2;
            b.Denominator = 4;

            var set = new HashSet<Rational> { a, b };

            Assert.AreEqual(1, set.Count);
        }
    }
}