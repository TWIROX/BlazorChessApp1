namespace BlazorChessApp1.Client.Services
{
    public class GameStateService
    {
        private readonly Dictionary<string, bool> _inCheck = new();

        public bool GetInCheck(string color) => _inCheck.TryGetValue(color, out var v) && v;        

        public void SetInCheck(string color, bool value)
        {
            _inCheck[color] = value;
        }

    }
}
