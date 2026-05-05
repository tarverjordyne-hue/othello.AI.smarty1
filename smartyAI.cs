using System;
using System.Collections.Generic;
using Othello.Contract; // This links to the game rules

namespace Othello.AI.Smarty
{
    public class SmartyAI : IOthelloAI
    {
        // This is the "Score" function. It counts your pieces vs opponent pieces.
        private int Evaluate(IGameState state, int player)
{
    int opponent = 3 - player;
    int score = 0;

    // 1. Piece Count (Basic Score)
    score += (state.GetScore(player) - state.GetScore(opponent));

    // 2. Corner Bonus (Massive Advantage)
    // Corners are (0,0), (0,7), (7,0), (7,7)
    int[] corners = { 0, 7 };
    foreach (int row in corners)
    {
        foreach (int col in corners)
        {
            int occupant = state.GetOccupant(row, col);
            if (occupant == player) score += 100;
            else if (occupant == opponent) score -= 100;
        }
    }

    // 3. Mobility (How many moves can you make vs them?)
    // If you trap your opponent so they have 0 moves, you usually win.
    int myMoves = state.GetPossibleMoves(player).Count;
    int opponentMoves = state.GetPossibleMoves(opponent).Count;
    score += (myMoves - opponentMoves) * 5;

    return score;
}

        public Move GetMove(IGameState state)
        {
            // We start the search at Depth 5 (looking 5 moves ahead)
            var bestMove = Negamax(state, 5, int.MinValue, int.MaxValue, state.CurrentPlayer);
            return bestMove.move;
        }

        // The Negamax Algorithm with Alpha-Beta Pruning
        private (Move move, int score) Negamax(IGameState state, int depth, int alpha, int beta, int player)
        {
            if (depth == 0 || state.GameOver)
            {
                return (null, Evaluate(state, player));
            }

            Move bestMove = null;
            int maxScore = int.MinValue;

            foreach (var move in state.GetPossibleMoves())
            {
                // Try the move
                IGameState nextState = state.ApplyMove(move);
                
                // Recurse: Note the negative sign (Negamax logic)
                int score = -Negamax(nextState, depth - 1, -beta, -alpha, 3 - player).score;

                if (score > maxScore)
                {
                    maxScore = score;
                    bestMove = move;
                }

                // Alpha-Beta Pruning (This makes it fast!)
                alpha = Math.Max(alpha, score);
                if (alpha >= beta) break; 
            }

            return (bestMove, maxScore);
        }
    }
}