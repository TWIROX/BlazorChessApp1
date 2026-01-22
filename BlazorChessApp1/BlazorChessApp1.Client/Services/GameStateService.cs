using System.Net.NetworkInformation;

namespace BlazorChessApp1.Client.Services
{
    public class GameStateService
    {   
        public record CheckInfo(bool InCheck, List<((int x, int y) pos, string attacker)> Attackers); 
        private readonly Dictionary<string, CheckInfo> _inCheck = new();

        public bool GetInCheck(string color)
            //try to get the value from the dictionary, if it exists return the InCheck property, otherwise return false
            => _inCheck.TryGetValue(color, out var v) && v.InCheck;

        public (bool InCheck, IReadOnlyList<((int x, int y) pos, string attacker)>) GetCheckInfo(string color)
            => _inCheck.TryGetValue(color, out var v) ? (v.InCheck, v.Attackers.AsReadOnly()) : (false, new List<((int x, int y), string)>().AsReadOnly());

        public void SetInCheck(string color, bool inCheck)
        {
            _inCheck[color] = new CheckInfo(inCheck, new List<((int x, int y), string)>());
        }
        public void SetInCheck(string color, (bool InCheck, IEnumerable<((int x, int y) pos, string attacker)> Attackers) status)
        {
            var attackersList = status.Attackers?.ToList() ?? new List<((int x, int y), string)>();
            _inCheck[color] = new CheckInfo(status.InCheck, attackersList);
        }
    }
}
