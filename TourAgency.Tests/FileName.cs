
using NUnit.Framework;
using TourAgency.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TourAgency.Tests
{
    [TestFixture]
    public class TouristTests
    {
        [TestCase("Luka", true)]
        [TestCase("Michael", true)]
        [TestCase("გიორგი", true)]
        [TestCase("Nika123", false)]
        [TestCase("Luka!", false)]
        [TestCase("Ana Maria", false)]
        [TestCase("", false)]
        public void Tourist_ShouldValidateNameCorrectly(string name, bool expected)
        {
            // Arrange
            Tourists tourist = new Tourists
            {
                TouristName = name,
                TouristSurname = "Shergelashvili",
                TouristPersonalNumber = "12345678901",
                PhoneNumber = "599123456"
            };

            var context = new ValidationContext(tourist);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(
                tourist, context, results, true);

            // Assert
            Assert.That(isValid, Is.EqualTo(expected));
        }

        [TestCase("Shergelashvili", true)]
        [TestCase("Smith", true)]
        [TestCase("გიორგაძე", true)]
        [TestCase("Smith123", false)]
        [TestCase("Smith!", false)]
        [TestCase("", false)]
        public void Tourist_ShouldValidateSurnameCorrectly(string surname, bool expected)
        {
            // Arrange
            Tourists tourist = new Tourists
            {
                TouristName = "Luka",
                TouristSurname = surname,
                TouristPersonalNumber = "12345678901",
                PhoneNumber = "599123456"
            };
            var context = new ValidationContext(tourist);
            var results = new List<ValidationResult>();
            // Act
            bool isValid = Validator.TryValidateObject(
                tourist, context, results, true);
            // Assert
            Assert.That(isValid, Is.EqualTo(expected));
        }


        [TestCase("1234567890")]
        [TestCase("123456789012")]
        [TestCase("12345abc901")]
        [TestCase("")]
        public void Tourist_ShouldRejectInvalidPersonalNumbers(string personalNumber)
        {
            // Arrange
            Tourists tourist = new Tourists
            {
                TouristName = "Luka",
                TouristSurname = "Shergelashvili",
                TouristPersonalNumber = personalNumber,
                PhoneNumber = "599123456"
            };

            var context = new ValidationContext(tourist);
            var results = new List<ValidationResult>();

            // Act
            bool isValid = Validator.TryValidateObject(
                tourist, context, results, true);

            // Assert
            Assert.IsFalse(isValid);
        }
    }
}
