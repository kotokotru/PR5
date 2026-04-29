using Xunit;
using BlazorApp2;

namespace ConverterTests
{
    public class WeightConversionTests
    {
        [Fact]
        public void ConvertWeight_1KgToGrams_Returns1000()
        {
            double result = ConverterLogic.ConvertWeightLogic(1, "kg", "g");
            Assert.Equal(1000, result);
        }

        [Fact]
        public void ConvertWeight_WrongExpectation_ShouldFail()
        {
            double result = ConverterLogic.ConvertWeightLogic(1, "kg", "g");
            Assert.Equal(1, result);
        }

        [Fact]
        public void IsValueTooLarge_15000_ReturnsTrue()
        {
            bool result = ConverterLogic.IsValueTooLarge(15000);
            Assert.True(result);
        }
    }
}