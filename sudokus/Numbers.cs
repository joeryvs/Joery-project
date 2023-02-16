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