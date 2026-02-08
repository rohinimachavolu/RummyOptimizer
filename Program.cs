using System;
using System.Linq;

namespace RummyOptimizer
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           RUMMY HAND OPTIMIZER - MAIN MENU                   ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine("Choose an option:");
            Console.WriteLine("  1. Run Algorithm Tests (Quick - shows algorithm working)");
            Console.WriteLine("  2. Run Monte Carlo Simulation (Comprehensive analysis)");
            Console.WriteLine("  3. Quick Simulation (10,000 hands)");
            Console.WriteLine("  4. RL vs Optimal Comparison (Train & compare Q-Learning agent)");
            Console.Write("\nEnter choice (1-4): ");
            
            string choice = Console.ReadLine()?.Trim() ?? "1";

            switch (choice)
            {
                case "1":
                    RunAlgorithmTests();
                    break;
                case "2":
                    RunFullSimulation();
                    break;
                case "3":
                    RunQuickSimulation();
                    break;
                case "4":
                    RLComparison.RunComparison();
                    break;
                default:
                    Console.WriteLine("Invalid choice. Running algorithm tests...");
                    RunAlgorithmTests();
                    break;
            }
        }

        static void RunAlgorithmTests()
        {
            Console.WriteLine("\n=== Rummy Hand Optimizer - Algorithm Tests ===\n");
            CompareAlgorithms();
            TestEdgeCases();
            Console.WriteLine("\n=== Tests Complete! ===");
        }

        static void RunQuickSimulation()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║           QUICK SIMULATION: 10,000 Hands                     ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

            var simulation = new MonteCarloSimulation(seed: 42);
            var results = simulation.Run(10_000, showProgress: true);
            
            results.Display();
            results.DisplayDistribution(15);
            
            Console.WriteLine("\n✓ Simulation complete!");
        }

        static void RunFullSimulation()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║        MONTE CARLO SIMULATION - LAW OF LARGE NUMBERS        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝\n");

            Console.WriteLine("This demonstrates convergence as sample size increases.\n");

            // Different sample sizes to show convergence
            int[] sampleSizes = { 1000, 10_000, 100_000 };
            
            foreach (int n in sampleSizes)
            {
                Console.WriteLine($"\n{'═',60}");
                Console.WriteLine($" Running Simulation: {n:N0} hands");
                Console.WriteLine($"{'═',60}");
                
                var simulation = new MonteCarloSimulation(seed: 42);
                var results = simulation.Run(n, showProgress: true);
                
                results.Display();
                
                if (n <= 10_000)
                {
                    results.DisplayDistribution(10);
                }
            }

            // Ask if user wants final million-hand simulation
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║ Run final 1,000,000 hand simulation? (takes ~30-60 seconds) ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.Write("\nContinue? (y/n): ");
            
            if (Console.ReadLine()?.ToLower() == "y")
            {
                Console.WriteLine($"\n{'═',60}");
                Console.WriteLine(" FINAL COMPREHENSIVE SIMULATION: 1,000,000 hands");
                Console.WriteLine($"{'═',60}\n");
                
                var finalSim = new MonteCarloSimulation(seed: 42);
                var finalResults = finalSim.Run(1_000_000, showProgress: true);
                
                finalResults.Display();
                finalResults.DisplayDistribution(15);
                
                SaveResultsToCSV(finalResults);
            }
            
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                  SIMULATION COMPLETE!                        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        }

        static void CompareAlgorithms()
        {
            Console.WriteLine("--- Algorithm Comparison on Random Hands ---\n");
            
            var deck = new Deck(seed: 42);
            var greedyEval = new GreedyEvaluator();
            var optimalEval = new OptimalEvaluator();
            
            for (int i = 1; i <= 3; i++)
            {
                deck.Shuffle();
                var hand = deck.DealRummyHand();
                
                Console.WriteLine($"{'═',60}");
                Console.WriteLine($"                    HAND {i}");
                Console.WriteLine($"{'═',60}");
                HandUtils.DisplayHand(hand);
                
                var greedyResult = greedyEval.Evaluate(hand);
                var optimalResult = optimalEval.Evaluate(hand);
                
                greedyResult.Display();
                optimalResult.Display();
                
                Console.WriteLine("\n┌─────────────────────────────────────────────────────────┐");
                Console.WriteLine("│                     COMPARISON                          │");
                Console.WriteLine("├─────────────────────────────────────────────────────────┤");
                Console.WriteLine($"│ Greedy Deadwood:  {greedyResult.DeadwoodPoints,3} points                           │");
                Console.WriteLine($"│ Optimal Deadwood: {optimalResult.DeadwoodPoints,3} points                           │");
                
                int improvement = greedyResult.DeadwoodPoints - optimalResult.DeadwoodPoints;
                if (improvement > 0)
                {
                    Console.WriteLine($"│ Improvement:      {improvement,3} points (Optimal is better!)   │");
                }
                else if (improvement == 0)
                {
                    Console.WriteLine($"│ Result: Both algorithms found same solution            │");
                }
                Console.WriteLine("└─────────────────────────────────────────────────────────┘");
                
                optimalEval.DisplayStatistics();
                Console.WriteLine();
            }
        }

        static void TestEdgeCases()
        {
            Console.WriteLine("\n--- Edge Case Testing ---\n");
            var optimalEval = new OptimalEvaluator();
            
            // Perfect hand
            Console.WriteLine("{'═',60}");
            Console.WriteLine("            Edge Case: Perfect Hand (0 deadwood)");
            Console.WriteLine($"{'═',60}");
            var perfectHand = new List<Card>
            {
                new Card(Suit.Hearts, Rank.Three),
                new Card(Suit.Hearts, Rank.Four),
                new Card(Suit.Hearts, Rank.Five),
                new Card(Suit.Spades, Rank.Seven),
                new Card(Suit.Spades, Rank.Eight),
                new Card(Suit.Spades, Rank.Nine),
                new Card(Suit.Hearts, Rank.Jack),
                new Card(Suit.Diamonds, Rank.Jack),
                new Card(Suit.Clubs, Rank.Jack),
                new Card(Suit.Spades, Rank.King),
                new Card(Suit.Diamonds, Rank.King),
                new Card(Suit.Clubs, Rank.King),
                new Card(Suit.Hearts, Rank.King)
            };
            
            HandUtils.DisplayHand(perfectHand, "Perfect Hand");
            var result = optimalEval.Evaluate(perfectHand);
            result.Display();
            optimalEval.DisplayStatistics();
        }

        static void SaveResultsToCSV(SimulationResults results)
        {
            try
            {
                string filename = $"rummy_simulation_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                
                using (var writer = new System.IO.StreamWriter(filename))
                {
                    writer.WriteLine("Deadwood,Count,Percentage");
                    
                    var sorted = results.DeadwoodDistribution.OrderBy(kv => kv.Key);
                    foreach (var entry in sorted)
                    {
                        double pct = entry.Value * 100.0 / results.TotalTrials;
                        writer.WriteLine($"{entry.Key},{entry.Value},{pct:F4}");
                    }
                }
                
                Console.WriteLine($"\n✓ Results saved to: {filename}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Could not save CSV: {ex.Message}");
            }
        }
    }
}