using CricInfo_LLD.Enums;
using CricInfo_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Services
{
    public class ScoringService
    {
        public void AddBall(Match match, BallType type, int runs = 0, bool isWicket = false)
        {
            if (match.Status != MatchStatus.Live || match.CurrentInnings == null)
                throw new InvalidOperationException("Match not live");

            var ball = new Ball(type, runs, isWicket);
            match.CurrentInnings.AddBall(ball);
        }
    }
}
