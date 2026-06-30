namespace TheLastShop.Data
{
    public static class GameResultData
    {
        public static int Money;
        public static int Customers;
        public static int Independence;
        public static int Competition;
        public static int MonopolyPower;
        public static EndingType EndingType;

        public static void SetResult(GameStats stats, EndingType endingType)
        {
            Money = stats.Money;
            Customers = stats.Customers;
            Independence = stats.Independence;
            Competition = stats.Competition;
            MonopolyPower = stats.MonopolyPower;
            EndingType = endingType;
        }
    }
}
