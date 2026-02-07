using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CricInfo_LLD.Models
{
    public class Team
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; }
        public List<Player> Players { get; }

        public Team(string name, List<Player> players)
        {
            Name = name;
            Players = players;
        }
    }
}
