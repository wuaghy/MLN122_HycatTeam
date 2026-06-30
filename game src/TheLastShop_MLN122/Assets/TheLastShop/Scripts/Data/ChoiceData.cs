namespace TheLastShop.Data
{
    [System.Serializable]
    public class ChoiceData
    {
        public string Id;
        public string Text;
        public string Feedback;
        public int MoneyEffect;
        public int CustomersEffect;
        public int IndependenceEffect;
        public int CompetitionEffect;
        public int MonopolyPowerEffect;

        public ChoiceData(
            string id,
            string text,
            string feedback,
            int moneyEffect,
            int customersEffect,
            int independenceEffect,
            int competitionEffect,
            int monopolyPowerEffect)
        {
            Id = id;
            Text = text;
            Feedback = feedback;
            MoneyEffect = moneyEffect;
            CustomersEffect = customersEffect;
            IndependenceEffect = independenceEffect;
            CompetitionEffect = competitionEffect;
            MonopolyPowerEffect = monopolyPowerEffect;
        }
    }
}
