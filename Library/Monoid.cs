namespace Library
{
    public class Monoid<T>
    {
        private T _value;

        public Monoid(T value)
        {
            _value = value;
        }

        public T GetValue
        {
            get { return _value; }
        }

        public Monoid<Toutput> Bind<Toutput>(Func<T, Toutput> @func)
        {
            return new Monoid<Toutput>(func(this.GetValue));
        }
    }
}