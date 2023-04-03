namespace sudokus
{
    public static class NumbersExtensions
    {
        public static string GetNumString(this Numbers num)
        {
            return num switch
            {
                Numbers.Zero => "!",
                Numbers.One => "1",
                Numbers.Two => "2",
                Numbers.Three => "3",
                Numbers.Four => "4",
                Numbers.Five => "5",
                Numbers.Six => "6",
                Numbers.Seven => "7",
                Numbers.Eight => "8",
                Numbers.Nine => "9",
                _ => throw new NotImplementedException(),
            };
        }


        public static Color GetColor(this Numbers num)
        {
            return num switch
            {
                Numbers.Zero => Color.AntiqueWhite,
                Numbers.One => Color.Brown,
                Numbers.Two => Color.RebeccaPurple,
                Numbers.Three => Color.RoyalBlue,
                Numbers.Four => Color.Gray,
                Numbers.Five => Color.Goldenrod,
                Numbers.Six => Color.Violet,
                Numbers.Seven => Color.FloralWhite,
                Numbers.Eight => Color.Firebrick,
                Numbers.Nine => Color.DodgerBlue,
                _ => throw new NotImplementedException(),
            };
        }

        public static Brush GetBrush(this Numbers num)
        {
            return new SolidBrush(num.GetColor());
        }

        public static IEnumerator<Numbers> GetValidNumbers()
        {
            yield return Numbers.One;
            yield return Numbers.Two;
            yield return Numbers.Three;
            yield return Numbers.Four;
            yield return Numbers.Five;
            yield return Numbers.Six;
            yield return Numbers.Seven;
            yield return Numbers.Eight;
            yield return Numbers.Nine;
        }
        public static Numbers[] GetValidNums()
        {
            return new Numbers[] {
            Numbers.One,
            Numbers.Two,
            Numbers.Three,
            Numbers.Four,
            Numbers.Five,
            Numbers.Six,
            Numbers.Seven,
            Numbers.Eight,
            Numbers.Nine,
        };
        }
    }
}