using System.Collections.Generic;

namespace TheLastShop.Data
{
    [System.Serializable]
    public class RoundData
    {
        public int RoundNumber;
        public string Title;
        public string Description;
        public string BackgroundSpritePath;
        public string TheoryTitle;
        public string TheoryContent;
        public string TheorySource;
        public List<ChoiceData> Choices;

        public RoundData(
            int roundNumber,
            string title,
            string description,
            string backgroundSpritePath,
            string theoryTitle,
            string theoryContent,
            string theorySource,
            List<ChoiceData> choices)
        {
            RoundNumber = roundNumber;
            Title = title;
            Description = description;
            BackgroundSpritePath = backgroundSpritePath;
            TheoryTitle = theoryTitle;
            TheoryContent = theoryContent;
            TheorySource = theorySource;
            Choices = choices;
        }
    }
}
