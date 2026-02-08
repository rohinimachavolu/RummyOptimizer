using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Result of evaluating a Rummy hand
    /// </summary>
    public class HandEvaluation
    {
        /// <summary>
        /// The selected melds that minimize deadwood
        /// </summary>
        public List<Meld> SelectedMelds { get; set; }
        
        /// <summary>
        /// Cards that couldn't be grouped into melds
        /// </summary>
        public List<Card> Deadwood { get; set; }
        
        /// <summary>
        /// Total deadwood points
        /// </summary>
        public int DeadwoodPoints { get; set; }
        
        /// <summary>
        /// Whether this hand can declare (0 deadwood)
        /// </summary>
        public bool CanDeclare => DeadwoodPoints == 0;
        
        /// <summary>
        /// Number of cards successfully melded
        /// </summary>
        public int MeldedCards => SelectedMelds.Sum(m => m.Count);
        
        /// <summary>
        /// Time taken to evaluate (for performance tracking)
        /// </summary>
        public TimeSpan EvaluationTime { get; set; }
        
        /// <summary>
        /// Algorithm used for evaluation
        /// </summary>
        public string Algorithm { get; set; }

        public HandEvaluation()
        {
            SelectedMelds = new List<Meld>();
            Deadwood = new List<Card>();
            DeadwoodPoints = 0;
            Algorithm = "Unknown";
        }

        public void Display()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║ Hand Evaluation Result ({Algorithm})");
            Console.WriteLine("╠════════════════════════════════════════════════════════════╣");
            
            if (SelectedMelds.Any())
            {
                Console.WriteLine("║ Selected Melds:");
                foreach (var meld in SelectedMelds)
                {
                    Console.WriteLine($"║   • {meld}");
                }
            }
            else
            {
                Console.WriteLine("║ Selected Melds: None");
            }
            
            Console.WriteLine("║");
            
            if (Deadwood.Any())
            {
                Console.Write("║ Deadwood: ");
                Console.WriteLine(string.Join(" ", Deadwood.OrderBy(c => c)));
            }
            else
            {
                Console.WriteLine("║ Deadwood: None");
            }
            
            Console.WriteLine("║");
            Console.WriteLine($"║ Deadwood Points: {DeadwoodPoints}");
            Console.WriteLine($"║ Melded Cards: {MeldedCards}/13");
            Console.WriteLine($"║ Can Declare: {(CanDeclare ? "YES ✓" : "NO")}");
            Console.WriteLine($"║ Evaluation Time: {EvaluationTime.TotalMilliseconds:F2}ms");
            Console.WriteLine("╚════════════════════════════════════════════════════════════╝");
        }

        public override string ToString()
        {
            return $"Deadwood: {DeadwoodPoints} pts, Melds: {SelectedMelds.Count}, " +
                   $"Algorithm: {Algorithm}";
        }
    }
}