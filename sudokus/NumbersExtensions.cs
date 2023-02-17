namespace sudokus
{
    public static class NumbersExtensions
    {
        private static Dictionary<Numbers, Image> _images = new Dictionary<Numbers, Image>();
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
            string fileNaam = num switch
            {
                Numbers.Zero => "Number_0.png",
                Numbers.One => "Number_1.png",
                Numbers.Two => "Number_2.png",
                Numbers.Three => "Number_3.png",
                Numbers.Four => "Number_4.png",
                Numbers.Five => "Number_5.png",
                Numbers.Six => "Number_6.png",
                Numbers.Seven => "Number_7.png",
                Numbers.Eight => "Number_8.png",
                Numbers.Nine => "Number_9.png",
                _ => "Number_0.png",
            };
            //object temp = sudokus.SudokuForm.resourceManage.GetObject(fileNaam);
            //Image t = (Image)temp;
            var t = sudokus.SudokuForm.GetImageByName(fileNaam);
            _images.Add(num, t);
            return t;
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