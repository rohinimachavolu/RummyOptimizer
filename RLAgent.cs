using System;
using System.Collections.Generic;
using System.Linq;

namespace RummyOptimizer
{
    /// <summary>
    /// Reinforcement Learning agent using Q-Learning to learn optimal meld selection
    /// </summary>
    public class RLAgent
    {
        private readonly MeldDetector detector;
        private Dictionary<string, Dictionary<int, double>> qTable;
        
        // Hyperparameters
        public double LearningRate { get; set; } = 0.1;
        public double DiscountFactor { get; set; } = 0.95;
        public double ExplorationRate { get; set; } = 1.0;
        public double ExplorationDecay { get; set; } = 0.995;
        public double MinExploration { get; set; } = 0.01;
        
        private Random random;
        
        // Training statistics
        public int EpisodesCompleted { get; private set; }
        public List<double> AverageRewards { get; private set; }
        
        public RLAgent(int? seed = null)
        {
            detector = new MeldDetector();
            qTable = new Dictionary<string, Dictionary<int, double>>();
            random = seed.HasValue ? new Random(seed.Value) : new Random();
            AverageRewards = new List<double>();
        }

        /// <summary>
        /// Trains the agent on random hands
        /// </summary>
        public void Train(int episodes, bool showProgress = true)
        {
            var deck = new Deck();
            int progressInterval = Math.Max(1, episodes / 20);
            
            double rewardSum = 0;
            int rewardCount = 0;

            for (int episode = 0; episode < episodes; episode++)
            {
                // Generate random hand
                deck.Reset();
                var hand = deck.DealRummyHand();
                
                // Play episode and learn
                double reward = PlayEpisode(hand);
                
                rewardSum += reward;
                rewardCount++;
                
                // Record average reward every 100 episodes
                if ((episode + 1) % 100 == 0)
                {
                    AverageRewards.Add(rewardSum / rewardCount);
                    rewardSum = 0;
                    rewardCount = 0;
                }
                
                // Decay exploration
                ExplorationRate = Math.Max(MinExploration, 
                                          ExplorationRate * ExplorationDecay);
                
                EpisodesCompleted++;
                
                // Show progress
                if (showProgress && (episode + 1) % progressInterval == 0)
                {
                    double percentComplete = (episode + 1) * 100.0 / episodes;
                    Console.Write($"\rTraining: {percentComplete:F1}% " +
                                $"({episode + 1:N0}/{episodes:N0} episodes) " +
                                $"ε={ExplorationRate:F3}");
                }
            }
            
            if (showProgress)
            {
                Console.WriteLine($"\rTraining: 100.0% ({episodes:N0}/{episodes:N0} episodes) - Complete!");
            }
        }

        /// <summary>
        /// Plays one episode and returns the reward (negative deadwood)
        /// </summary>
        private double PlayEpisode(List<Card> hand)
        {
            var allMelds = detector.FindAllMelds(hand);
            
            if (!allMelds.Any())
            {
                // No melds possible, return penalty
                return -HandUtils.CalculateDeadwood(hand);
            }

            var usedCards = new HashSet<Card>();
            var selectedMelds = new List<Meld>();
            var availableMelds = new List<Meld>(allMelds);
            
            // Sequential decision making
            while (availableMelds.Any())
            {
                // Get current state
                string state = GetStateRepresentation(hand, usedCards);
                
                // Choose action (which meld to select, or stop)
                int action = ChooseAction(state, availableMelds.Count);
                
                // Action = -1 means stop selecting melds
                if (action == -1 || action >= availableMelds.Count)
                    break;
                
                var chosenMeld = availableMelds[action];
                
                // Calculate reward before applying action
                string nextState;
                double reward;
                
                // Apply action if valid
                if (CanUseMeld(chosenMeld, usedCards))
                {
                    selectedMelds.Add(chosenMeld);
                    foreach (var card in chosenMeld.Cards)
                    {
                        usedCards.Add(card);
                    }
                    
                    // Calculate reward (negative deadwood = reward)
                    var remainingCards = hand.Where(c => !usedCards.Contains(c)).ToList();
                    reward = -HandUtils.CalculateDeadwood(remainingCards);
                    
                    // Get next state
                    nextState = GetStateRepresentation(hand, usedCards);
                }
                else
                {
                    // Invalid action, give penalty
                    reward = -10;
                    nextState = state;
                }
                
                // Remove melds that overlap with used cards
                var oldAvailableCount = availableMelds.Count;
                availableMelds = availableMelds.Where(m => CanUseMeld(m, usedCards)).ToList();
                
                // Q-Learning update
                UpdateQValue(state, action, reward, nextState, oldAvailableCount);
            }
            
            // Final reward
            var finalDeadwood = hand.Where(c => !usedCards.Contains(c)).ToList();
            return -HandUtils.CalculateDeadwood(finalDeadwood);
        }

        /// <summary>
        /// Chooses action using epsilon-greedy strategy
        /// </summary>
        private int ChooseAction(string state, int numActions)
        {
            // Actions: 0 to numActions-1 = select meld, -1 = stop
            
            // Exploration: random action
            if (random.NextDouble() < ExplorationRate)
            {
                // 20% chance to stop, 80% chance to select a meld
                if (random.NextDouble() < 0.2)
                    return -1;
                return random.Next(numActions);
            }
            
            // Exploitation: best known action
            if (!qTable.ContainsKey(state))
            {
                return random.NextDouble() < 0.2 ? -1 : random.Next(numActions);
            }
            
            var stateActions = qTable[state];
            if (!stateActions.Any())
            {
                return random.NextDouble() < 0.2 ? -1 : random.Next(numActions);
            }
            
            // Get best action, making sure it's valid
            var bestAction = stateActions.OrderByDescending(kv => kv.Value).First().Key;
            
            // If best action is out of range, return stop
            if (bestAction >= numActions)
                return -1;
            
            return bestAction;
        }

        /// <summary>
        /// Updates Q-value using Q-learning formula
        /// </summary>
        private void UpdateQValue(string state, int action, double reward, 
                                  string nextState, int nextActionCount)
        {
            // Initialize Q-table entries
            if (!qTable.ContainsKey(state))
                qTable[state] = new Dictionary<int, double>();
            
            if (!qTable[state].ContainsKey(action))
                qTable[state][action] = 0.0;
            
            // Get max Q-value for next state
            double maxNextQ = 0.0;
            if (qTable.ContainsKey(nextState) && qTable[nextState].Any())
            {
                maxNextQ = qTable[nextState].Values.Max();
            }
            
            // Q-learning update: Q(s,a) = Q(s,a) + α[r + γ*max(Q(s',a')) - Q(s,a)]
            double currentQ = qTable[state][action];
            double newQ = currentQ + LearningRate * (reward + DiscountFactor * maxNextQ - currentQ);
            qTable[state][action] = newQ;
        }

        /// <summary>
        /// Evaluates a hand using learned policy (greedy, no exploration)
        /// </summary>
        public HandEvaluation Evaluate(List<Card> hand)
        {
            var result = new HandEvaluation { Algorithm = "RL (Q-Learning)" };
            var allMelds = detector.FindAllMelds(hand);
            
            if (!allMelds.Any())
            {
                result.Deadwood = new List<Card>(hand);
                result.DeadwoodPoints = HandUtils.CalculateDeadwood(hand);
                return result;
            }

            var usedCards = new HashSet<Card>();
            var selectedMelds = new List<Meld>();
            var availableMelds = new List<Meld>(allMelds);
            
            // Greedy policy (no exploration)
            int maxIterations = 10; // Prevent infinite loops
            int iterations = 0;
            
            while (availableMelds.Any() && iterations < maxIterations)
            {
                string state = GetStateRepresentation(hand, usedCards);
                
                // Choose best action from Q-table
                int action = GetBestAction(state, availableMelds.Count);
                
                if (action == -1 || action >= availableMelds.Count)
                    break;
                
                var chosenMeld = availableMelds[action];
                
                if (CanUseMeld(chosenMeld, usedCards))
                {
                    selectedMelds.Add(chosenMeld);
                    foreach (var card in chosenMeld.Cards)
                    {
                        usedCards.Add(card);
                    }
                }
                
                availableMelds = availableMelds.Where(m => CanUseMeld(m, usedCards)).ToList();
                iterations++;
            }
            
            result.SelectedMelds = selectedMelds;
            result.Deadwood = hand.Where(c => !usedCards.Contains(c)).ToList();
            result.DeadwoodPoints = HandUtils.CalculateDeadwood(result.Deadwood);
            
            return result;
        }

        /// <summary>
        /// Gets best action from Q-table (pure exploitation)
        /// </summary>
        private int GetBestAction(string state, int numActions)
        {
            if (!qTable.ContainsKey(state) || !qTable[state].Any())
            {
                return -1; // Stop if no learned policy
            }
            
            return qTable[state].OrderByDescending(kv => kv.Value).First().Key;
        }

        /// <summary>
        /// Creates a state representation (simplified - uses deadwood as state)
        /// </summary>
        private string GetStateRepresentation(List<Card> hand, HashSet<Card> usedCards)
        {
            var remaining = hand.Where(c => !usedCards.Contains(c)).ToList();
            int deadwood = HandUtils.CalculateDeadwood(remaining);
            int remainingCount = remaining.Count;
            
            // Simple state: (remaining_cards, deadwood_range)
            int deadwoodBucket = deadwood / 10; // Bucket into groups of 10
            return $"{remainingCount}_{deadwoodBucket}";
        }

        private bool CanUseMeld(Meld meld, HashSet<Card> usedCards)
        {
            return meld.Cards.All(c => !usedCards.Contains(c));
        }

        /// <summary>
        /// Gets statistics about learned Q-table
        /// </summary>
        public void DisplayStatistics()
        {
            Console.WriteLine("\n--- RL Agent Statistics ---");
            Console.WriteLine($"Episodes Completed: {EpisodesCompleted:N0}");
            Console.WriteLine($"Q-Table States: {qTable.Count:N0}");
            Console.WriteLine($"Total Q-Values: {qTable.Sum(kv => kv.Value.Count):N0}");
            Console.WriteLine($"Final Exploration Rate: {ExplorationRate:F4}");
            
            if (AverageRewards.Any())
            {
                Console.WriteLine($"Initial Avg Reward: {AverageRewards.First():F2}");
                Console.WriteLine($"Final Avg Reward: {AverageRewards.Last():F2}");
                Console.WriteLine($"Improvement: {AverageRewards.Last() - AverageRewards.First():F2}");
            }
        }
    }
}