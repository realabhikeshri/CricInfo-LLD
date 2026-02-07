using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Models
{
    public class Over
    {
        public int OverNumber { get; }
        public List<Ball> Balls { get; } = new();

        public Over(int overNumber)
        {
            OverNumber = overNumber;
        }

        public bool IsCompleted => Balls.Count == 6;

        public void AddBall(Ball ball)
        {
            if (IsCompleted)
                throw new InvalidOperationException("Over already completed");

            Balls.Add(ball);
        }
    }
}
