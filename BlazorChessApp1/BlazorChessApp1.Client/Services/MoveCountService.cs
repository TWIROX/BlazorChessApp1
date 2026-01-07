namespace BlazorChessApp1.Client.Services;

public class MoveCountService
{
    private readonly Dictionary<string, int> _counts = new();

    public int Get(string color)
    {
        return _counts.TryGetValue(color, out var v) ? v : 0;
    }

    public void Increment(string color)
    {
        _counts[color] = Get(color) + 1;
    }

    public void Reset(string color)
    {
        _counts[color] = 0;
    }
    
}
