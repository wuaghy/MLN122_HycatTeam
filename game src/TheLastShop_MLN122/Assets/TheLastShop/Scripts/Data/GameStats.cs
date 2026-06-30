using System.Globalization;

namespace TheLastShop.Data
{
    [System.Serializable]
    public class GameStats
    {
        public int Money;
        public int Customers;
        public int Independence;
        public int Competition;
        public int MonopolyPower;

        public GameStats(int money, int customers, int independence, int competition, int monopolyPower)
        {
            Money = money;
            Customers = customers;
            Independence = independence;
            Competition = competition;
            MonopolyPower = monopolyPower;
        }

        public static GameStats CreateInitialStats()
        {
            return new GameStats(28500, 142, 65, 70, 5);
        }

        public void Apply(ChoiceData choice)
        {
            Money += choice.MoneyEffect;
            Customers += choice.CustomersEffect;
            Independence += choice.IndependenceEffect;
            Competition += choice.CompetitionEffect;
            MonopolyPower += choice.MonopolyPowerEffect;
        }

        public string GetFormattedMoney()
        {
            return Money.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + "đ";
        }
    }
}
