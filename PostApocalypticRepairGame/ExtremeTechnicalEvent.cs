using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostApocalypticRepairGame
{
    public class ExtremeTechnicalEvent : GameEvent
    {
        public override void Execute(int round, ref int repairedRobots)
        {
            if (round % 12 == 0)
            {
                repairedRobots *= 2;
            }
        }
    }
}

