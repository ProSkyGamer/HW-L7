namespace Runtime.Utility
{
    public class Buffer<T>
    {
        public T[] Elements;
        public int Length;

        public Buffer(int initialCapacity)
        {
            Elements = new T[initialCapacity];
        }
    }
}