using System;

namespace TicTacToe.Service
{
    public class TicTacToeGame
    {
        private char[] _board;
        private char _playerSymbol = 'X';
        private char _computerSymbol = 'O';

        private int[] _winningLine = null;

        public TicTacToeGame()
        {
            _board = new char[9];
            for (int i = 0; i < 9; i++)
                _board[i] = ' ';
        }

        public string Play()
        {
            while (true)
            {
                Console.Clear();
                DrawBoard();

                PlayerMove();
                if (CheckWin(_playerSymbol))
                {
                    Console.Clear();
                    DrawBoard();
                    return "Win";
                }

                if (IsDraw())
                {
                    Console.Clear();
                    DrawBoard();
                    return "Draw";
                }

                ComputerMove();
                if (CheckWin(_computerSymbol))
                {
                    Console.Clear();
                    DrawBoard();
                    return "Lose";
                }

                if (IsDraw())
                {
                    Console.Clear();
                    DrawBoard();
                    return "Draw";
                }
            }
        }

        private void DrawBoard()
        {
            Console.WriteLine("Хрестики-нулики");
            Console.WriteLine();

            for (int i = 0; i < 9; i += 3)
            {
                PrintCell(i);
                Console.Write("|");
                PrintCell(i + 1);
                Console.Write("|");
                PrintCell(i + 2);
                Console.WriteLine();

                if (i < 6)
                    Console.WriteLine("---+---+---");
            }

            Console.WriteLine();
            Console.WriteLine("Клітинки: 1–9");
        }

        private void PrintCell(int index)
        {
            if (_winningLine != null &&
                Array.Exists(_winningLine, i => i == index))
            {
                Console.Write($"[{_board[index]}]");
            }
            else
            {
                Console.Write($" {_board[index]} ");
            }
        }

        private void PlayerMove()
        {
            int move;

            while (true)
            {
                Console.Write("Ваш хід (1-9): ");
                var input = Console.ReadLine();

                if (int.TryParse(input, out move) &&
                    move >= 1 && move <= 9 &&
                    _board[move - 1] == ' ')
                {
                    break;
                }

                Console.WriteLine("Невірний хід. Спробуйте ще раз.");
            }

            _board[move - 1] = _playerSymbol;
        }

        private void ComputerMove()
        {
            var random = new Random();
            int move;

            do
            {
                move = random.Next(0, 9);
            }
            while (_board[move] != ' ');

            _board[move] = _computerSymbol;
        }

        private bool CheckWin(char symbol)
        {
            int[,] wins =
            {
                {0,1,2},{3,4,5},{6,7,8},
                {0,3,6},{1,4,7},{2,5,8},
                {0,4,8},{2,4,6}
            };

            for (int i = 0; i < wins.GetLength(0); i++)
            {
                if (_board[wins[i, 0]] == symbol &&
                    _board[wins[i, 1]] == symbol &&
                    _board[wins[i, 2]] == symbol)
                {
                    _winningLine = new int[]
                    {
                        wins[i, 0],
                        wins[i, 1],
                        wins[i, 2]
                    };
                    return true;
                }
            }

            return false;
        }

        private bool IsDraw()
        {
            foreach (var cell in _board)
            {
                if (cell == ' ')
                    return false;
            }
            return true;
        }
    }
}
