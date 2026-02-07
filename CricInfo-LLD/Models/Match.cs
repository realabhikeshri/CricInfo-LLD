using CricInfo_LLD.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Models
{
    public class Match
    {
        public Guid Id { get; } = Guid.NewGuid();
        public Team TeamA { get; }
        public Team TeamB { get; }

        public MatchStatus Status { get; private set; }
        public Innings? CurrentInnings { get; private set; }

        public Match(Team teamA, Team teamB)
        {
            TeamA = teamA;
            TeamB = teamB;
            Status = MatchStatus.Scheduled;
        }

        public void StartMatch()
        {
            Status = MatchStatus.Live;
            CurrentInnings = new Innings(TeamA);
        }

        public void EndMatch()
        {
            Status = MatchStatus.Completed;
        }
    }
}
