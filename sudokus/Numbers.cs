namespace sudokus
{
    public enum Numbers
    {
        Zero,
        One,
        Two,
        Three,
        Four,
        Five,
        Six,
        Seven,
        Eight,
        Nine,
        
    }

    public static class NumbersExtensions
    {
        private static Dictionary<Numbers,Image> _images = new Dictionary<Numbers,Image>();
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
            };
        }

        public static Image GetImage(this Numbers num)
        {
            if (_images.ContainsKey(num))
            {
                return _images[num];
            }
            Image temp = num switch
            {
                Numbers.Zero => throw new NotImplementedException(),
                Numbers.One => throw new NotImplementedException(),
                Numbers.Two => throw new NotImplementedException(),
                Numbers.Three => throw new NotImplementedException(),
                Numbers.Four => throw new NotImplementedException(),
                Numbers.Five => throw new NotImplementedException(),
                Numbers.Six => throw new NotImplementedException(),
                Numbers.Seven => throw new NotImplementedException(),
                Numbers.Eight => throw new NotImplementedException(),
                Numbers.Nine => throw new NotImplementedException(),
                _ => throw new NotImplementedException(),
            };
            _images.Add(num,temp);
            return temp;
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

        public static System.Collections.Generic.IEnumerator<Numbers> getValidNumbers()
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