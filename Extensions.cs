namespace AdventOfCode;

public static class EnumerableExtensions
{
    public static IEnumerable<T> Tap<T>(this IEnumerable<T> source, Action<T> action)
    {
        return Iterator();

        IEnumerable<T> Iterator()
        {
            foreach (var item in source)
            {
                action(item);
                yield return item;
            }
        }
    }
}
