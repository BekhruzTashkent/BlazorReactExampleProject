public class Debouncer(int debounceInterval)
{
    private readonly Dictionary<string, Timer> timers = [];

    public void Debounce(string key, Action action)
    {
        if (timers.TryGetValue(key, out Timer? value))
        {
            value.Change(debounceInterval, Timeout.Infinite);
        }
        else
        {
            action(); // Немедленное выполнение действия при первом вызове

            Timer timer = new(_ =>
            {
                timers.Remove(key);
                
            }, null, debounceInterval, Timeout.Infinite);

            timers.TryAdd(key, timer);
        }
    }
}