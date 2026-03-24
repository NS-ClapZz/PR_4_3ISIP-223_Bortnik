using Pr_4;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace UnitTestProject {
    [TestClass]
    public class UnitTest1 {
        [TestMethod]
        public void f1Positive() {
            Assert.AreEqual(0.5, Calc.f1(0, 0.5, 1), 0.001);
            Assert.AreEqual(4.3649, Calc.f1(2, 2, 2), 0.001);
            Assert.AreEqual(double.PositiveInfinity, Calc.f1(1, 1, 1));
            Assert.AreEqual(double.PositiveInfinity, Calc.f1(0, 0, 1));
        }

        [TestMethod]
        public void f2Positive() {
            Assert.AreEqual(9.23052, Calc.f2(1, 1, Math.Exp  ), 0.001);
            Assert.AreEqual(2.84147, Calc.f2(1, 1, x => x * x), 0.001);
            Assert.AreEqual(3.22257, Calc.f2(1, 1, Math.Sinh ), 0.001);
        }

        [TestMethod]
        public void f2Negative() {
            Assert.ThrowsException<NullReferenceException>(() => Calc.f2(1, 1, null));
        }

        [TestMethod]
        public void f3Positive() {
            Assert.AreEqual(0, Calc.f3(0, 0, 1), 0.001);
            Assert.AreEqual(-1.246, Calc.f3(1, 1, 2), 0.001);
            Assert.AreEqual(5.900, Calc.f3(1, 1, 3), 0.001);
        }

        [TestMethod]
        public void f3Negative() {
            Assert.AreEqual(double.NaN, Calc.f3(1, 1, double.NaN));
            Assert.AreEqual(double.NaN, Calc.f3(1, double.NaN, double.NaN));
            Assert.AreEqual(double.NaN, Calc.f3(double.NaN, double.NaN, double.NaN));
        }
    }
}