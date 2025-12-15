using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostApocalypticRepairGame
{
    public class EventFactory
    {
        public static GameEvent GetEvent(int round) => round % 12 == 0 ? new ExtremeTechnicalEvent() : new GameEvent();
    }
}