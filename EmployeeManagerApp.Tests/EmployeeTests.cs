
using NUnit.Framework;
using EmployeeManagerApp.Models;
using System;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
        {
            // ARRANGE
            var employee = new Employee { Salary = 60000m };
            decimal expectedBonus = 6000m;

            // ACT
            decimal actualBonus = employee.CalculateAnnualBonus();

            // ASSERT
            Assert.That(actualBonus, Is.EqualTo(expectedBonus));
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
            // ARRANGE
            var employee = new Employee { Salary = -5000m };

            // ACT & ASSERT
            Assert.Throws<ArgumentException>(
                () => employee.CalculateAnnualBonus());
        }
    }
}
