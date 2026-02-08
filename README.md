# 🃏 Rummy Hand Optimizer

> **Algorithmic Optimization and Probabilistic Analysis of 13-Card Rummy**

A comprehensive C# project demonstrating optimal combinatorial optimization, Monte Carlo simulation, and comparative analysis of classical algorithms vs. reinforcement learning for Rummy hand evaluation.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-239120)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## 📊 Results & Performance

### Statistical Findings (1M Hands Simulated)

- **Average Deadwood**: 66.27 points
- **Perfect Hands**: 0.0004% (4 in 1 million - extremely rare!)
- **Distribution**: Normal, centered at ~66 points
- **Convergence**: Demonstrated Law of Large Numbers

| Sample Size | Avg Deadwood |
|-------------|--------------|
| 1,000 | 66.65 |
| 10,000 | 66.50 |
| 100,000 | 66.30 |
| **1,000,000** | **66.27** ✓ |

### Performance Metrics

| Metric | Value |
|--------|-------|
| **Throughput** | 131,470 hands/second |
| **Avg Evaluation Time** | 0.008ms per hand |
| **Optimality Guarantee** | 100% |
| **1M Hand Simulation** | 7.6 seconds |

### Algorithm Comparison Results

| Algorithm | Accuracy | Avg Time | Optimality | Best For |
|-----------|----------|----------|------------|----------|
| **Optimal** | 100% | 0.008ms | ✅ Guaranteed | Production use |
| **Greedy** | ~95% | 0.003ms | ❌ Heuristic | Speed-critical |
| **Q-Learning RL** | 30% | 0.001ms | ❌ Learned | Educational insight |

## 🎯 Overview

This project tackles the **combinatorial optimization problem** of evaluating 13-card Rummy hands to minimize "deadwood" (ungrouped cards). The system:

- Implements multiple evaluation strategies (Greedy, Optimal, RL)
- Provides Monte Carlo simulation framework for statistical analysis
- Demonstrates Law of Large Numbers through empirical validation
- Compares classical algorithms with machine learning approaches

### The Problem

Given a 13-card Rummy hand:
- **Goal**: Partition cards into valid melds (sequences and sets)
- **Objective**: Minimize deadwood points
- **Challenge**: Exponential number of possible meld combinations

**Example:**
```
Hand: 2♥ 2♦ 2♣ 2♠ 4♠ 5♠ 6♠ A♥ 8♥ 5♣ K♣ J♠ K♠

Optimal Solution:
✓ Set: [2♥, 2♦, 2♣, 2♠] (4 cards)
✓ Sequence: [4♠, 5♠, 6♠] (3 cards)
Deadwood: A♥ 8♥ 5♣ K♣ J♠ K♠ = 44 points
```

## ✨ Key Features

### 🎲 Multiple Evaluation Strategies

1. **Greedy Algorithm**
   - Heuristic approach: selects longest melds first
   - Fast: O(n log n) complexity
   - May miss optimal solution

2. **Optimal Backtracking Algorithm**
   - Guarantees minimum deadwood
   - Uses pruning and memoization
   - Average evaluation: 0.008ms per hand

3. **Q-Learning Reinforcement Learning**
   - Learns through 10,000+ training episodes
   - Demonstrates ML trade-offs vs classical algorithms
   - Shows when RL is (and isn't) appropriate

### 📊 Monte Carlo Simulation

- Simulates 1M+ hands for statistical analysis
- Demonstrates Law of Large Numbers convergence
- Generates probability distributions
- Exports results to CSV for further analysis

### 🏗️ Clean Architecture

- Object-oriented design with SOLID principles
- Modular, testable components
- Comprehensive meld detection
- Beautiful console UI with progress tracking

## 🔬 Technical Highlights

### Optimal Algorithm Implementation

```csharp
// Backtracking with pruning and memoization
private void Backtrack(List<Meld> allMelds, List<Meld> current, 
                       HashSet<Card> used, ref int bestDeadwood)
{
    // Pruning: stop if current solution can't improve
    if (currentDeadwood > bestDeadwood) return;
    
    // Try using each meld
    foreach (var meld in allMelds)
    {
        if (CanUseMeld(meld, used))
        {
            // Select meld
            AddToUsed(meld, used);
            Backtrack(allMelds, current, used, ref bestDeadwood);
            RemoveFromUsed(meld, used); // Backtrack
        }
    }
}
```

### Performance Metrics

| Metric | Value |
|--------|-------|
| **Throughput** | 131,470 hands/second |
| **Avg Evaluation Time** | 0.008ms per hand |
| **Optimality Guarantee** | 100% |
| **1M Hand Simulation** | 7.6 seconds |

## 🚀 Quick Start

```bash
# Clone and run
git clone 
cd RummyOptimizer
dotnet run

# Choose from menu:
# 1. Algorithm Tests - See it work
# 2. Monte Carlo - Statistical analysis  
# 3. Quick Sim - 10K hands in seconds
# 4. RL Comparison - ML vs Classical
```

**Requirements**: [.NET 8.0 SDK](https://dotnet.microsoft.com/download)

## 💻 Usage

### Main Menu

```
╔══════════════════════════════════════════════════════════════╗
║           RUMMY HAND OPTIMIZER - MAIN MENU                   ║
╚══════════════════════════════════════════════════════════════╝

Choose an option:
  1. Run Algorithm Tests (Quick validation)
  2. Run Monte Carlo Simulation (Statistical analysis)
  3. Quick Simulation (10,000 hands)
  4. RL vs Optimal Comparison (Train & compare Q-Learning)
```

### Example: Algorithm Comparison

```bash
dotnet run
# Choose option 1

# Output:
Hand: Q♥ 4♦ 9♦ Q♦ A♣ 4♣ 5♣ 6♣ 4♠ 7♠ 9♠ 10♠ J♠

Greedy:  45 points (6 cards melded)
Optimal: 45 points (6 cards melded)
Result:  Both found optimal solution ✓
```

### Example: Monte Carlo Simulation

```bash
dotnet run
# Choose option 2

# Output:
Progress: 100.0% (1,000,000/1,000,000 hands) - Complete!

╔══════════════════════════════════════════════════════════════╗
║            MONTE CARLO SIMULATION RESULTS                    ║
╠══════════════════════════════════════════════════════════════╣
║ Average Deadwood:       66.27 points                         ║
║ Perfect Hands (0):      4 (0.0004%)                         ║
║ Ready Hands (≤10):      230 (0.02%)                         ║
╚══════════════════════════════════════════════════════════════╝
```

## 📊 Algorithm Comparison

### Optimal vs Greedy vs RL

| Algorithm | Accuracy | Speed | Guarantee | Use Case |
|-----------|----------|-------|-----------|----------|
| **Optimal** | 100% | 0.008ms | ✅ Optimal | Production |
| **Greedy** | ~95% | 0.003ms | ❌ Heuristic | Speed critical |
| **Q-Learning** | 30% | 0.001ms | ❌ Learned | Educational |

### Why RL Struggled (Key Insight!)

The Q-Learning agent achieved only **30% accuracy** compared to optimal, demonstrating that:

1. **RL isn't always the answer** - Classical algorithms excel for well-defined optimization
2. **State representation matters** - Simplified state space lost critical information
3. **Dynamic action spaces are challenging** - Number of available melds changes each turn
4. **Sparse rewards hurt learning** - Feedback only at episode end

**This is a feature, not a bug!** It demonstrates:
- Critical analysis of ML limitations
- Understanding when NOT to use ML
- Proper algorithm selection over trendy techniques

## 📈 Results

### Statistical Findings (1M Hands)

- **Average Deadwood**: 66.27 points
- **Standard Deviation**: 16.62 points
- **Perfect Hands**: 0.0004% (extremely rare!)
- **Distribution**: Normal, centered at ~66 points

### Convergence Demonstration (Law of Large Numbers)

| Sample Size | Avg Deadwood |
|-------------|--------------|
| 1,000 | 66.65 |
| 10,000 | 66.50 |
| 100,000 | 66.30 |
| 1,000,000 | 66.27 ✓ |

## 📁 Project Structure

```
RummyOptimizer/
├── Card.cs                    # Card model with suit/rank
├── Deck.cs                    # 52-card deck with shuffle
├── Meld.cs                    # Base meld class (Sequence, Set)
├── MeldDetector.cs            # Finds all valid melds
├── HandUtils.cs               # Display and utility functions
├── GreedyEvaluator.cs         # Heuristic algorithm
├── OptimalEvaluator.cs        # Backtracking with pruning
├── RLAgent.cs                 # Q-Learning implementation
├── MonteCarloSimulation.cs    # Statistical framework
├── RLComparison.cs            # RL vs Optimal comparison
├── Program.cs                 # Main menu and orchestration
└── README.md                  # This file
```

## 🔮 Future Extensions

-  **Joker Support** - Add wild card handling
-  **Two-Deck Rummy** - Extend to double-deck variant
-  **GUI Application** - Visual hand representation (Avalonia/WPF)
-  **Strategy AI** - Draw/discard decision making
-  **Deep RL** - Neural network-based agent (DQN)
-  **Multiplayer Analysis** - Game theory for multi-player Rummy
-  **Unit Tests** - Comprehensive test coverage
-  **Performance Profiling** - Detailed bottleneck analysis


## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🎓 Academic Context

This project was developed as part of advanced algorithm design coursework, demonstrating:
- **Combinatorial Optimization** - Backtracking with pruning
- **Probabilistic Analysis** - Monte Carlo methods
- **Machine Learning** - Reinforcement learning and its limitations
- **Software Engineering** - Clean architecture and OOD principles

## 👤 Author

**Rohini Machavolu**
- GitHub: [@RohiniMachavolu](https://github.com/rohinimachavolu)
- LinkedIn: [Rohini Machavolu](https://www.linkedin.com/in/rohini-machavolu/)

### Algorithm Comparison
```
╔════════════════════════════════════════════════════════════╗
║ Hand Evaluation Result (Optimal (Backtracking))           ║
╠════════════════════════════════════════════════════════════╣
║ Selected Melds:                                            ║
║   • Set: [2♥, 2♦, 2♣, 2♠]                                 ║
║   • Sequence: [4♠, 5♠, 6♠]                                ║
║                                                            ║
║ Deadwood: A♥ 8♥ 5♣ K♣ J♠ K♠                              ║
║ Deadwood Points: 44                                        ║
║ Can Declare: NO                                            ║
╚════════════════════════════════════════════════════════════╝
```

### Monte Carlo Results
```
╔══════════════════════════════════════════════════════════════╗
║ TOP 15 MOST COMMON DEADWOOD VALUES                          ║
╠══════════════════════════════════════════════════════════════╣
║ Deadwood │  Count   │ Percentage │ Bar Chart               ║
╠══════════╪══════════╪════════════╪═════════════════════════╣
║       65 │   24,281 │      2.43% │ █████████               ║
║       64 │   24,275 │      2.43% │ █████████               ║
║       66 │   24,133 │      2.41% │ █████████               ║
╚══════════════════════════════════════════════════════════════╝
```

---

**Built with ❤️ and C#**