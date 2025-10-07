using Microsoft.VisualStudio.TestTools.UnitTesting;
using LFMP.Temperatura;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LFMP.Temperatura.Tests
{
    [TestClass()]
    public class TemperatureConverterTests
    {
        [TestMethod()]
        public void CelsiusToFahrenheitTest()
        {
            TemperatureConverter converter = new TemperatureConverter();
            double result = converter.CelsiusToFahrenheit(0);
            Assert.AreEqual(32, result);
          
        }

        [TestMethod()]
        public void FahrenheitToCelsiusTest()

        {
            TemperatureConverter converter = new TemperatureConverter();
            double result = converter.FahrenheitToCelsius(32);
            Assert.AreEqual(0, result);
        }
    }
}