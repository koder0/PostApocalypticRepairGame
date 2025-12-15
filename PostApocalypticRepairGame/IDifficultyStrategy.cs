using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostApocalypticRepairGame
{
    public interface IDifficultyStrategy
    {
        void Apply(int round, ref int repairedRobots);
    }
}
