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
            return System.DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff").Replace("-",null);
        }
    }
}