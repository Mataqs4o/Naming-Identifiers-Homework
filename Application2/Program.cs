using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;

namespace mines
{
    public class Minesweeper
    {
        public class ScoreEntry 
        {
            private string playername;

            private int points;

            public string playerName    
            {
                get
                {
                    return playerName;
                }

                set
                {
                    playerName = value;
                }
            }

            public int Points
            {
                get
                {
                    return points;
                }

                set
                {
                    points = value;
                }
            }

            public ScoreEntry()
            {
            }

            public ScoreEntry  (string name, int points)
            {
                this.playerName = name;
                this.points = points;
            }
        }

        private static void Main(string[] аrgs)
        {
            string command = string.Empty;
            char[,] board = CreateGameField();
            char[,] bombs = PlaceBombs();
            int revealedCellsCoun = 0;
            bool hasSteppedOnMine = false;
            List<ScoreEntry> highScores= new List<ScoreEntry>(6);
            int row = 0;
            int colum = 0;
            bool isNewGame = true;
            const int MaxSafeCells = 35;
            bool hasWon = false;
            bool flag = true;
            bool grum = true;

            do
            {
                if (flag)
                {
                    Console.WriteLine(
                        "Lets play minesweeper, try to find all safe cells ."
                        + " the command 'top' shows the scores, 'restart' starts a new game, 'exit' leaves the game");
                    PrintBoard(board);
                    isNewGame = false;
                }

                Console.Write(" Give row and a collum : ");
                command = Console.ReadLine().Trim();
                if (command.Length >= 3)
                {
                    if (int.TryParse(command[0].ToString(), out row) &&
                       int.TryParse(command[2].ToString(), out column) &&
                       row <= board.GetLength(0) &&
                       column <= board.GetLength(1))
                    {
                        command = "turn";
                    }
                }

                switch (command)
                {
                    case "top":
                        PrintScoreboard(highScores);
                        break;
                    case "restart":
                        board = CreateGameField();
                        bombs = PlaceBombs();
                        PrintBoard(board);
                        hasSteppedOnMine = false;
                        isNewGame = false;
                        break;  
                    case "exit":
                        Console.WriteLine("Bye!");
                        break;
                    case "turn":
                        if (bombs[row, column] != '*')
                        {
                            if (bombs[row, column] == '-')
                            {
                                PerformMove(board, bombs, row, column);
                                revealedCellsCount++;
                            }

                            if (MaxSafeCells == revealedCellsCount)
                            {
                                hasWon = true;
                            }
                            else
                            {
                                PrintBoard(board);
                            }
                        }
                        else
                        {
                            hasSteppedOnMine = true;
                        }

                        break;
                    default:
                        Console.WriteLine("\n error invalid command \n");
                        break;
                }

                if (grum)
                {
                    if (hasSteppedOnMine)
                    {
                        PrintBoard(bombs);
                        Console.Write($"Died like a hero with {0} points. " + "give yourself a nickname: ", revealedCellsCount);
                        string nickname = Console.ReadLine();
                        ScoreEntry currentScore = new ScoreEntry(nickname, revealedCellsCount);
                        if (highScores.Count < 5)
                        {
                            highScores.Add(currentScore);
                        }
                        else
                        {
                            for (int i = 0; i < highScores.Count; i++)
                            {
                                if (highScores[i].Points < currentScore.Points)
                                {
                                    highScores.Insert(i, currentScore);
                                    highScores.RemoveAt(highScores.Count - 1);
                                    break;
                                }
                        }
                    }

                        highScores.Sort((ScoreEntry a, ScoreEntry b) => b.PlayerName.CompareTo(a.PlayerName));
                        highScores.Sort((ScoreEntry a, ScoreEntry b) => b.Points.CompareTo(a.Points));
                        PrintScoreboard(highScores);

                        board = CreateGameField();
                        bombs = PlaceBombs();
                        revealedCellsCount = 0;
                        hasSteppedOnMine = false;
                        isNewGame = true;
                    }

                    if (hasWon)
                    {
                        Console.WriteLine("\nGood job u did it.\n");
                        PrintBoard(bombs);
                        Console.WriteLine("Place your name: ");
                        string winnerName = Console.ReadLine();
                        ScoreEntry winnerScore = new ScoreEntry(winnerName, revealedCellsCount);
                        highScores.Add(winnerScore);
                        PrintScoreboard(highScores);
                        board = CreateGameField();
                        bombs = PlaceBombs();
                        revealedCellsCount = 0;
                        hasWon = false;
                        isNewGame = true;
                    }
                }
            } while (command != "exit");

            Console.Read();
        }

        private static void PrintScoreboard(List<ScoreEntry> scores)
        {
            Console.WriteLine("\nPoints:");
            if (scores.Count > 0)
            {
                for (int i = 0; i < scores.Count; i++)
                {
                    Console.WriteLine("{0}. {1} --> {2} boxes",
                        i + 1,
                        scores[i].PlayerName,
                        scores[i].Points);
                }

                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("empty board!\n");
            }
        }

        private static void PerformMove(char[,] board, char[,] bombs, int row, int column)
        {
            char adjacentBombs = CountAdjacentMines(bombs, row, column);
            bombs[row, column] = adjacentBombs;
            board[row, column] = adjacentBombs;
        }

        private static void PrintBoard(char[,] board)
        {
            int rows = board.GetLength(0);
            int columns = board.GetLength(1);
            Console.WriteLine("\n    0 1 2 3 4 5 6 7 8 9");
            Console.WriteLine("   ---------------------");
            for (int i = 0; i < rows; i++)
            {
                Console.Write("{0} | ", i);
                for (int j = 0; j < columns; j++)
                {
                    Console.Write(string.Format("{0} ", board[i, j]));
                }

                Console.Write("|");
                Console.WriteLine();
            }

            Console.WriteLine("   ---------------------\n");
        }

        private static char[,] CreateGameField()
        {
            int boardRows = 5;
            int boardColumns = 10;
            char[,] board = new char[boardRows, boardColumns];
            for (int i = 0; i < boardRows; i++)
            {
                for (int j = 0; j < boardColumns; j++)
                {
                    board[i, j] = '?';
                }
            }

            return board;
        }

        private static char[,] PlaceBombs()
        {
            int rows = 5;
            int columns = 10;
            char[,] gameField = new char[rows, columns];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    gameField[i, j] = '-';
                }
            }

            List<int> bombPositions = new List<int>();
            while (bombPositions.Count < 15)
            {
                Random random = new Random();
                int cellIndex = random.Next(50);
                if (!bombPositions.Contains(cellIndex))
                {
                    bombPositions.Add(cellIndex);
                }
            }

            foreach (int position in bombPositions)
            {
                int row = position / columns;
                int column = position % columns;
                if (column == 0 && position != 0)
                {
                    row--;
                    column = columns;
                }
                else
                {
                    column++;
                }

                gameField[row, column - 1] = '*';
            }

            return gameField;
        }

        private static void CalculateAdjacentMines(char[,] board)
        {
            int rows = board.GetLength(0);
            int columns = board.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (board[i, j] != '*')
                    {
                        char adjacentBombs = CountAdjacentMines(board, i, j);
                        board[i, j] = adjacentBombs;
                    }
                }
            }
        }

        private static char CountAdjacentMines(char[,] board, int row, int column)
        {
            int bombCount = 0;
            int rows = board.GetLength(0);
            int columns = board.GetLength(1);

            if (row - 1 >= 0 && board[row - 1, column] == '*')
            {
                bombCount++;
            }

            if (row + 1 < rows && board[row + 1, column] == '*')
            {
                bombCount++;
            }

            if (column - 1 >= 0 && board[row, column - 1] == '*')
            {
                bombCount++;
            }

            if (column + 1 < columns && board[row, column + 1] == '*')
            {
                bombCount++;
            }

            if (row - 1 >= 0 && column - 1 >= 0 && board[row - 1, column - 1] == '*')
            {
                bombCount++;
            }

            if (row - 1 >= 0 && column + 1 < columns && board[row - 1, column + 1] == '*')
            {
                bombCount++;
            }

            if (row + 1 < rows && column - 1 >= 0 && board[row + 1, column - 1] == '*')
            {
                bombCount++;
            }

            if (row + 1 < rows && column + 1 < columns && board[row + 1, column + 1] == '*')
            {
                bombCount++;
            }

            return char.Parse(bombCount.ToString());
        }
    }
}