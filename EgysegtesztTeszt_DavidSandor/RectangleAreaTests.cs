using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.IO;
using Egysegteszt_DavidSandor;

namespace EgysegtesztTeszt_DavidSandor
{
    [TestClass]
    public class RectangleAreaTests
    {
        [TestMethod]
        public void Normal()
        {
            double result = 50;
            Assert.AreEqual(result, Rectangle.CalculateArea(5,10));
        }
        [TestMethod]
        public void Nulla_szel()
        {
            double result = 0;
            Assert.AreEqual(result, Rectangle.CalculateArea(0, 10));
        }
        [TestMethod]
        public void Nulla_mag()
        {
            double result = 0;
            Assert.AreEqual(result, Rectangle.CalculateArea(1, 0));
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Negativ_szel()
        {
            double result = 0;
            Assert.AreEqual(result, Rectangle.CalculateArea(-5, 10));
        }
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Negativ_mag()
        {
            double result = 0;
            Assert.AreEqual(result, Rectangle.CalculateArea(10, -5));
        }
        [TestMethod]
        public void Nagyszamok()
        {
            double result = 2000000000000;
            Assert.AreEqual(result, Rectangle.CalculateArea(1000000, 2000000));
        }
        [TestMethod]
        public void Nemegeszszamok()
        {
            double result = 36.9;
            Assert.AreEqual(result, Rectangle.CalculateArea(4.5, 8.2));
        }
    }
}
