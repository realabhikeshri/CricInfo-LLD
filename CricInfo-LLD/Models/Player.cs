using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Models
{
    public class Player
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; }

        public int Runs { get; private set; }
        public int BallsFaced { get; private set; }
        public bool IsOut { get; private set; }

        public Player(string name)
        {
            Name = name;
        }

        public void ScoreRuns(int runs)
        {
            Runs += runs;
            BallsFaced++;
        }

        public void GetOut()
        {
            IsOut = true;
            BallsFaced++;
        }
    }
}
