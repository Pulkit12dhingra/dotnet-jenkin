using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Calculator;
namespace Calc_Testing
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void TestSum()
        {
            Arithmatic_Calculations obj = new Arithmatic_Calculations();
            int sumValue= obj.Add(2, 3);
            Assert.AreEqual(5, sumValue);
        }

        [TestMethod]
        public void TestSub()
        {
            Arithmatic_Calculations obj = new Arithmatic_Calculations();
            int sumValue = obj.Substract(3, 2);
            Assert.AreEqual(1, sumValue);
        }

        [TestMethod]
        public void TestMultiply()
        {
            Arithmatic_Calculations obj = new Arithmatic_Calculations();
            int sumValue = obj.Multiply(3, 2);
            Assert.AreEqual(6, sumValue);
        }

        [TestMethod]
        public void TestDivide()
        {
            Arithmatic_Calculations obj = new Arithmatic_Calculations();
            int sumValue = obj.Divide(4, 2);
            Assert.AreEqual(2, sumValue);
        }

        [TestMethod]
        public void Add_WithZero_ReturnsOtherOperand()
        {
            var calculator = new Arithmatic_Calculations();
            Assert.AreEqual(7, calculator.Add(0, 7));
        }

        [TestMethod]
        public void Substract_WithNegativeOperand_ReturnsExpectedDifference()
        {
            var calculator = new Arithmatic_Calculations();
            Assert.AreEqual(-5, calculator.Substract(-3, 2));
        }

        [TestMethod]
        public void Multiply_WithZero_ReturnsZero()
        {
            var calculator = new Arithmatic_Calculations();
            Assert.AreEqual(0, calculator.Multiply(-8, 0));
        }

        [TestMethod]
        public void Divide_WithNegativeOperands_ReturnsTruncatedIntegerResult()
        {
            var calculator = new Arithmatic_Calculations();
            Assert.AreEqual(-2, calculator.Divide(-7, 3));
        }

        [TestMethod]
        [ExpectedException(typeof(DivideByZeroException))]
        public void DivideByZero_ThrowsDivideByZeroException()
        {
            var calculator = new Arithmatic_Calculations();
            calculator.Divide(7, 0);
        }
    }
}
