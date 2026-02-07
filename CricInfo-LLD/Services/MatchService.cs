using CricInfo_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Services
{
    public class MatchService
    {
        public Match CreateMatch(Team a, Team b)
        {
            return new Match(a, b);
        }

        public void StartMatch(Match match)
        {
            match.StartMatch();
        }

        public void EndMatch(Match match)
        {
            match.EndMatch();
        }
    }
}
