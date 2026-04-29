namespace BlazorApp2
{
    public static class ConverterLogic
    {
        private const double MaxRecommendedValue = 10000;

        public static double ConvertWeightLogic(double value, string fromUnit, string toUnit)
        {
            double kg = fromUnit switch
            {
                "g" => value / 1000,
                "t" => value * 1000,
                _ => value
            };
            return toUnit switch
            {
                "g" => kg * 1000,
                "t" => kg / 1000,
                _ => kg
            };
        }

        public static double ConvertLengthLogic(double value, string fromUnit, string toUnit)
        {
            double meters = fromUnit switch
            {
                "cm" => value / 100,
                "km" => value * 1000,
                _ => value
            };
            return toUnit switch
            {
                "cm" => meters * 100,
                "km" => meters / 1000,
                _ => meters
            };
        }

        public static bool IsValueTooLarge(double value) => value > MaxRecommendedValue;
    }
}