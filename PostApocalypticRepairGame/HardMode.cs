using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostApocalypticRepairGame
{
    public class HardMode : IDifficultyStrategy
    {
        public void Apply(int round, ref int repairedRobots)
        {
            if (round % 10 == 0) // EMP event occurs every 10th round
            {
                repairedRobots = (int)(repairedRobots * 0.7); // Reduce efficiency
            }
        }
    }
}
