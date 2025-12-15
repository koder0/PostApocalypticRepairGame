using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PostApocalypticRepairGame
{
    public class RobotRepairGame
    {
        private int technique = 20;
        private int totalRepaired = 0;
        private Random random = new Random();
        private List<int> repairs = new List<int>();
        private IDifficultyStrategy difficultyStrategy;
       

        public void StartGame()
        {
            string language = "english";
            string difficulty = "easy";
            bool noError = true;
            while (noError)
            {
                Console.Write("Choose language (English/Magyar): ");
                language = Console.ReadLine()?.ToLower();
                if (language == "magyar" || language == "english")
                {
                    Console.Write(language == "magyar" ? "Válassz nehézségi szintet (könnyű/nehéz): " : "Choose difficulty (easy/hard): ");
                    difficulty = Console.ReadLine()?.ToLower();
                    if ((language == "magyar" && (difficulty == "könnyű" || difficulty == "nehéz"))||(language == "englsih" && (difficulty == "easy" || difficulty == "hard")))
                    {
                        noError = false;
                    }
                    else
                    {
                        Console.WriteLine(language == "magyar" ? "Hibás nehézség!" : "Invalid difficulty!");
                    }
                }
                else
                {
                    Console.WriteLine(language == "magyar" ? "Hibás nyelv!" : "Invalid language!");
                }
            }
            difficultyStrategy = difficulty == "hard" ? new HardMode() : new EasyMode();

            Console.Write(language == "magyar" ? "Add meg a körök számát: " : "Enter number of rounds: ");
            if (!int.TryParse(Console.ReadLine(), out int rounds) || rounds <= 0)
            {
                Console.WriteLine(language == "magyar" ? "Hibás bemenet!" : "Invalid input!");
                return;
            }

            PlayRounds(rounds, language);
            EvaluateResults(language);
        }

        private void PlayRounds(int rounds, string language)
        {
            for (int round = 1; round <= rounds; round++)
            {
                int diceRoll = random.Next(0, 10);
                int repairedRobots = technique * diceRoll;

                GameEvent gameEvent = EventFactory.GetEvent(round);
                gameEvent.Execute(round, ref repairedRobots);

                difficultyStrategy.Apply(round, ref repairedRobots);

                repairedRobots = Math.Max(0, repairedRobots);
                totalRepaired += repairedRobots;
                repairs.Add(repairedRobots);

                Console.WriteLine($"{(language == "magyar" ? "Kör" : "Round")} {round}: {repairedRobots} {(language == "magyar" ? "robotot javítottál meg" : "robots repaired")}. {(language == "magyar" ? "Összesen javított robotok" : "Total repaired robots")}: {totalRepaired}");

                if (totalRepaired >= 5000)
                {
                    Console.WriteLine(language == "magyar" ? $"Elérted az 5000 robot javítását {round}. körben! Játék vége." : $"You repaired 5000 robots in round {round}! Game over.");
                    break;
                }

                totalRepaired = (int)(totalRepaired * 0.8);
                if (repairedRobots >= 50) technique++;
            }
        }

        private void EvaluateResults(string language)
        {
            int maxRepaired = repairs.Count > 0 ? repairs.Max() : 0;
            int maxRound = repairs.IndexOf(maxRepaired) + 1;
            double averageRepairs = repairs.Count > 0 ? (double)totalRepaired / repairs.Count : 0;
            int zeroRepairsRounds = repairs.Count(r => r == 0);

            Console.WriteLine(language == "magyar" ? $"Legtöbb javított robot ({maxRepaired}) a {maxRound}. körben." : $"Most repaired robots ({maxRepaired}) in round {maxRound}.");
            Console.WriteLine(language == "magyar" ? $"Átlagosan javított robotok: {averageRepairs:F2}" : $"Average repaired robots per round: {averageRepairs:F2}");
            Console.WriteLine(language == "magyar" ? $"0 robot javítása történt {zeroRepairsRounds} körben." : $"0 repaired robots happened in {zeroRepairsRounds} rounds.");
        }
    }
}

