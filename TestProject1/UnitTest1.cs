using Xunit;

namespace ConverterTests
{
    public class WeightConversionTests
    {
        [Fact]
        public void ConvertWeight_When1KgToGrams_ShouldReturn1000()
        {
            // Arrange
            double weightValue = 1;
            string weightFromUnit = "kg";
            string weightToUnit = "g";

            // Act - логика конвертации из компонента
            double kg = weightFromUnit switch
            {
                "g" => weightValue / 1000,
                "t" => weightValue * 1000,
                _ => weightValue
            };

            double result = weightToUnit switch
            {
                "g" => kg * 1000,
                "t" => kg / 1000,
                _ => kg
            };

            double expected = 1000;

            // Assert
            Assert.Equal(expected, result);
        }

    }
}