namespace Library
{
    public static class DictionaryExtensions
    {
        [Obsolete("Built in function has better accessibility")]
        public static Func<T1,T2> GetitemOrDefault<T1,T2>(this Dictionary<T1,T2> dict)
        {
            T2 test(T1 item)
            {
                if (dict.ContainsKey(item))
                {
                    return dict.GetValueOrDefault(item);
                }
                return default;
            }
            return test;
        }
    }
}