using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Compares Reinforcement Learning approach with Optimal algorithm
    /// </summary>
    public class RLComparison
    {
        public static void RunComparison()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     REINFORCEMENT LEARNING vs OPTIMAL ALGORITHM             ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine("This comparison demonstrates:");
            Console.WriteLine("  • RL learns through trial-and-error (10,000 training episodes)");
            Console.WriteLine("  • Optimal guarantees best solution through exhaustive search");
            Console.WriteLine("  • Trade-offs between learning and guaranteed optimality\n");

            // Train RL agent
            Console.WriteLine("{'═',60}");
            Console.WriteLine(" PHASE 1: Training RL Agent");
            Console.WriteLine($"{'═',60}\n");

            var rlAgent = new RLAgent(seed: 42);
            rlAgent.Train(episodes: 10_000, showProgress: true);
            rlAgent.DisplayStatistics();

            // Show learning curve
            DisplayLearningCurve(rlAgent);

            // Test on sample hands
            Console.WriteLine($"\n{'═',60}");
            Console.WriteLine(" PHASE 2: Testing on Sample Hands");
            Console.WriteLine($"{'═',60}\n");

            TestOnSampleHands(rlAgent);

            // Comprehensive evaluation
            Console.WriteLine($"\n{'═',60}");
            Console.WriteLine(" PHASE 3: Comprehensive Evaluation (1,000 test hands)");
            Console.WriteLine($"{'═',60}\n");

            EvaluatePerformance(rlAgent, 1000);

            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    KEY INSIGHTS                              ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ ✓ Optimal: Guarantees best solution, slower                 ║");
            Console.WriteLine("║ ✓ RL: Learns approximate policy, very fast                  ║");
            Console.WriteLine("║ ✓ RL approaches optimal with more training                  ║");
            Console.WriteLine("║ ✓ Trade-off: Optimality vs. Computational efficiency        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        }

        private static void DisplayLearningCurve(RLAgent agent)
        {
            if (!agent.AverageRewards.Any())
                return;

            Console.WriteLine("\n--- Learning Curve (Every 100 Episodes) ---");
            Console.WriteLine("Episode Range │ Avg Reward │ Visual");
            Console.WriteLine("══════════════╪════════════╪═════════════════════════════════");

            for (int i = 0; i < Math.Min(10, agent.AverageRewards.Count); i++)
            {
                int episodeStart = i * 100;
                int episodeEnd = (i + 1) * 100;
                double reward = agent.AverageRewards[i];
                
                // Normalize for visualization (reward is negative deadwood)
                int barLength = Math.Max(0, (int)((reward + 100) / 2)); // Scale to 0-50
                string bar = new string('█', Math.Min(barLength, 40));
                
                Console.WriteLine($"{episodeStart,6}-{episodeEnd,6} │ {reward,10:F2} │ {bar}");
            }
        }

        private static void TestOnSampleHands(RLAgent rlAgent)
        {
            var deck = new Deck(seed: 123);
            var optimalEval = new OptimalEvaluator();

            for (int i = 1; i <= 3; i++)
            {
                deck.Shuffle();
                var hand = deck.DealRummyHand();

                Console.WriteLine($"\n--- Test Hand {i} ---");
                HandUtils.DisplayHandCompact(hand);

                // Evaluate with both
                var rlResult = rlAgent.Evaluate(hand);
                var optimalResult = optimalEval.Evaluate(hand);

                Console.WriteLine($"\nRL Agent:       {rlResult.DeadwoodPoints} deadwood " +
                                $"({rlResult.SelectedMelds.Count} melds)");
                Console.WriteLine($"Optimal:        {optimalResult.DeadwoodPoints} deadwood " +
                                $"({optimalResult.SelectedMelds.Count} melds)");

                int gap = rlResult.DeadwoodPoints - optimalResult.DeadwoodPoints;
                if (gap == 0)
                {
                    Console.WriteLine("Result:         RL matched optimal! ✓");
                }
                else
                {
                    Console.WriteLine($"Optimality Gap: {gap} points");
                }
            }
        }

        private static void EvaluatePerformance(RLAgent rlAgent, int numTests)
        {
            Console.WriteLine($"Testing both algorithms on {numTests} random hands...\n");

            var deck = new Deck(seed: 456);
            var optimalEval = new OptimalEvaluator();

            int rlBetter = 0;
            int optimalBetter = 0;
            int tied = 0;

            double rlDeadwoodSum = 0;
            double optimalDeadwoodSum = 0;
            double gapSum = 0;

            var progressInterval = Math.Max(1, numTests / 20);

            for (int i = 0; i < numTests; i++)
            {
                deck.Reset();
                var hand = deck.DealRummyHand();

                var rlResult = rlAgent.Evaluate(hand);
                var optimalResult = optimalEval.Evaluate(hand);

                rlDeadwoodSum += rlResult.DeadwoodPoints;
                optimalDeadwoodSum += optimalResult.DeadwoodPoints;

                int gap = rlResult.DeadwoodPoints - optimalResult.DeadwoodPoints;
                gapSum += gap;

                if (gap < 0)
                    rlBetter++;
                else if (gap > 0)
                    optimalBetter++;
                else
                    tied++;

                if ((i + 1) % progressInterval == 0)
                {
                    double pct = (i + 1) * 100.0 / numTests;
                    Console.Write($"\rProgress: {pct:F1}% ({i + 1:N0}/{numTests:N0})");
                }
            }

            Console.WriteLine($"\rProgress: 100.0% ({numTests:N0}/{numTests:N0}) - Complete!\n");

            // Display results
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║              COMPREHENSIVE EVALUATION RESULTS                ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Test Hands:            {numTests,10:N0}                         ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ DEADWOOD COMPARISON                                          ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ RL Avg Deadwood:       {rlDeadwoodSum / numTests,10:F2} points                      ║");
            Console.WriteLine($"║ Optimal Avg Deadwood:  {optimalDeadwoodSum / numTests,10:F2} points                      ║");
            Console.WriteLine($"║ Average Gap:           {gapSum / numTests,10:F2} points                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ WIN/LOSS/TIE                                                 ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");

            double rlBetterPct = rlBetter * 100.0 / numTests;
            double optimalBetterPct = optimalBetter * 100.0 / numTests;
            double tiedPct = tied * 100.0 / numTests;

            Console.WriteLine($"║ RL Better:             {rlBetter,10:N0} ({rlBetterPct,5:F2}%)                 ║");
            Console.WriteLine($"║ Optimal Better:        {optimalBetter,10:N0} ({optimalBetterPct,5:F2}%)                 ║");
            Console.WriteLine($"║ Tied:                  {tied,10:N0} ({tiedPct,5:F2}%)                 ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ ACCURACY                                                     ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");

            double accuracy = tied * 100.0 / numTests;
            Console.WriteLine($"║ RL Accuracy:           {accuracy,10:F2}%                             ║");
            Console.WriteLine($"║ (Matches optimal solution)                                   ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        }
    }
}