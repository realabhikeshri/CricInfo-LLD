using CricInfo_LLD.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Models
{
    public class Ball
    {
        public BallType Type { get; }
        public int Runs { get; }
        public bool IsWicket { get; }

        public Ball(BallType type, int runs = 0, bool isWicket = false)
        {
            Type = type;
            Runs = runs;
            IsWicket = isWicket;
        }
    }
}
