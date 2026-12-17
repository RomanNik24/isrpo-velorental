namespace Velorental
{
    internal static class RentalPricing
    {
        public const int FirstDiscountedVisit = 3;
        public const int LoyaltyDiscountPercent = 5;

        public static decimal Calculate(decimal hourlyRate, int hours, int visit)
        {
            decimal total = hourlyRate * hours;
            return visit >= FirstDiscountedVisit
                ? total * (100 - LoyaltyDiscountPercent) / 100
                : total;
        }
    }
}
