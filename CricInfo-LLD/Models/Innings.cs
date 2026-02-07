using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Models
{
    public class Innings
    {
        public Team BattingTeam { get; }
        public int TotalRuns { get; private set; }
        public int Wickets { get; private set; }

        private readonly object _lock = new();
        private readonly List<Over> _overs = new();

        public Innings(Team battingTeam)
        {
            BattingTeam = battingTeam;
            _overs.Add(new Over(1));
        }

        public IReadOnlyList<Over> Overs => _overs;

        public void AddBall(Ball ball)
        {
            lock (_lock)
            {
                var currentOver = _overs.Last();

                currentOver.AddBall(ball);
                TotalRuns += ball.Runs;

                if (ball.IsWicket)
                    Wickets++;

                if (currentOver.IsCompleted)
                    _overs.Add(new Over(_overs.Count + 1));
            }
        }
    }
}
