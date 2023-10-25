namespace Library
{
    public static class RandomExtensions
    {
        public static string UniqueString(this Random r)
        {
            long t = r.Next();
            string p = t.ToString();
            return "unique_" + p;
        }
        public static string OtherUnique()
        {
           return System.DateTime.Now.ToShortTimeString();
        }
    }
}