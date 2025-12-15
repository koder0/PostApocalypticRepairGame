using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostApocalypticRepairGame
{
    public class EasyMode : IDifficultyStrategy
    {
        public void Apply(int round, ref int repairedRobots) { /* No additional effect in easy mode */ }
    }
}
