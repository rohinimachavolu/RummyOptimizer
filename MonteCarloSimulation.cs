using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Monte Carlo simulation for analyzing Rummy hand statistics
    /// </summary>
    public class MonteCarloSimulation
    {
        private readonly Deck deck;
        private readonly OptimalEvaluator evaluator;
        
        public MonteCarloSimulation(int? seed = null)
        {
            deck = new Deck(seed);
            evaluator = new OptimalEvaluator();
        }

        /// <summary>
        /// Runs simulation for specified number of trials
        /// </summary>
        public SimulationResults Run(int numTrials, bool showProgress = true)
        {
            var results = new SimulationResults { TotalTrials = numTrials };
            var stopwatch = Stopwatch.StartNew();
            
            int progressInterval = Math.Max(1, numTrials / 20); // Show 20 updates

            for (int i = 0; i < numTrials; i++)
            {
                // Generate random hand
                deck.Reset();
                var hand = deck.DealRummyHand();
                
                // Evaluate hand
                var evaluation = evaluator.Evaluate(hand);
                
                // Record results
                results.RecordTrial(evaluation);
                
                // Show progress
                if (showProgress && (i + 1) % progressInterval == 0)
                {
                    double percentComplete = (i + 1) * 100.0 / numTrials;
                    Console.Write($"\rProgress: {percentComplete:F1}% ({i + 1:N0}/{numTrials:N0} hands)");
                }
            }
            
            if (showProgress)
            {
                Console.WriteLine($"\rProgress: 100.0% ({numTrials:N0}/{numTrials:N0} hands) - Complete!");
            }
            
            results.TotalTime = stopwatch.Elapsed;
            results.Finalize();
            
            return results;
        }
    }

    /// <summary>
    /// Results from Monte Carlo simulation
    /// </summary>
    public class SimulationResults
    {
        public int TotalTrials { get; set; }
        public TimeSpan TotalTime { get; set; }
        
        // Deadwood statistics
        private List<int> deadwoodValues = new List<int>();
        public double AverageDeadwood { get; private set; }
        public int MinDeadwood { get; private set; }
        public int MaxDeadwood { get; private set; }
        public double StdDevDeadwood { get; private set; }
        
        // Declaration statistics
        public int PerfectHands { get; private set; } // 0 deadwood
        public int NearReadyHands { get; private set; } // <= 5 deadwood
        public int ReadyHands { get; private set; } // <= 10 deadwood
        
        // Meld statistics
        private List<int> meldCounts = new List<int>();
        public double AverageMelds { get; private set; }
        public int MaxMelds { get; private set; }
        
        // Deadwood distribution
        public Dictionary<int, int> DeadwoodDistribution { get; private set; } = new Dictionary<int, int>();
        
        // Performance
        public double AvgEvaluationTimeMs { get; private set; }

        public void RecordTrial(HandEvaluation eval)
        {
            int deadwood = eval.DeadwoodPoints;
            deadwoodValues.Add(deadwood);
            
            // Update distribution
            if (!DeadwoodDistribution.ContainsKey(deadwood))
                DeadwoodDistribution[deadwood] = 0;
            DeadwoodDistribution[deadwood]++;
            
            // Count declaration readiness
            if (deadwood == 0)
                PerfectHands++;
            if (deadwood <= 5)
                NearReadyHands++;
            if (deadwood <= 10)
                ReadyHands++;
            
            // Meld statistics
            meldCounts.Add(eval.SelectedMelds.Count);
        }

        public void Finalize()
        {
            if (deadwoodValues.Count == 0) return;
            
            // Calculate deadwood statistics
            AverageDeadwood = deadwoodValues.Average();
            MinDeadwood = deadwoodValues.Min();
            MaxDeadwood = deadwoodValues.Max();
            
            // Standard deviation
            double sumSquares = deadwoodValues.Sum(x => Math.Pow(x - AverageDeadwood, 2));
            StdDevDeadwood = Math.Sqrt(sumSquares / deadwoodValues.Count);
            
            // Meld statistics
            AverageMelds = meldCounts.Average();
            MaxMelds = meldCounts.Max();
            
            // Performance
            AvgEvaluationTimeMs = TotalTime.TotalMilliseconds / TotalTrials;
        }

        public void Display()
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║            MONTE CARLO SIMULATION RESULTS                    ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Total Hands Simulated: {TotalTrials,10:N0}                         ║");
            Console.WriteLine($"║ Total Simulation Time: {TotalTime.TotalSeconds,10:F2}s                        ║");
            Console.WriteLine($"║ Hands per Second:      {TotalTrials / TotalTime.TotalSeconds,10:F0}                         ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ DEADWOOD STATISTICS                                          ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Average Deadwood:      {AverageDeadwood,10:F2} points                      ║");
            Console.WriteLine($"║ Std Deviation:         {StdDevDeadwood,10:F2} points                      ║");
            Console.WriteLine($"║ Min Deadwood:          {MinDeadwood,10} points                      ║");
            Console.WriteLine($"║ Max Deadwood:          {MaxDeadwood,10} points                      ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ DECLARATION READINESS                                        ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            
            double perfectPct = PerfectHands * 100.0 / TotalTrials;
            double nearReadyPct = NearReadyHands * 100.0 / TotalTrials;
            double readyPct = ReadyHands * 100.0 / TotalTrials;
            
            Console.WriteLine($"║ Perfect (0 deadwood):  {PerfectHands,10:N0} ({perfectPct,5:F2}%)                 ║");
            Console.WriteLine($"║ Near Ready (≤5):       {NearReadyHands,10:N0} ({nearReadyPct,5:F2}%)                 ║");
            Console.WriteLine($"║ Ready (≤10):           {ReadyHands,10:N0} ({readyPct,5:F2}%)                 ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ MELD STATISTICS                                              ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Average Melds:         {AverageMelds,10:F2}                              ║");
            Console.WriteLine($"║ Max Melds:             {MaxMelds,10}                              ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ PERFORMANCE                                                  ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Avg Time per Hand:     {AvgEvaluationTimeMs,10:F3}ms                        ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        }

        public void DisplayDistribution(int topN = 10)
        {
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║ TOP {topN} MOST COMMON DEADWOOD VALUES                            ║");
            Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║ Deadwood │  Count   │ Percentage │ Bar Chart               ║");
            Console.WriteLine("╠══════════╪══════════╪════════════╪═════════════════════════╣");
            
            var sorted = DeadwoodDistribution.OrderByDescending(kv => kv.Value).Take(topN);
            
            foreach (var entry in sorted)
            {
                int deadwood = entry.Key;
                int count = entry.Value;
                double pct = count * 100.0 / TotalTrials;
                
                int barLength = (int)(pct * 20 / 100 * 20); // Scale to fit
                string bar = new string('█', Math.Min(barLength, 20));
                
                Console.WriteLine($"║ {deadwood,8} │ {count,8:N0} │ {pct,9:F2}% │ {bar,-24}║");
            }
            
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        }
    }
}