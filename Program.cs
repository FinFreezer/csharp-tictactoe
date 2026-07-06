namespace TicTacToeGame {
    class Program
    {
        public struct BoardIndex
        {
            public int Slot;
            public bool Chosen;
            public char ToDraw;

            public BoardIndex(int slot, bool chosen, char toDraw)
            {
                Slot = slot;
                Chosen = chosen;
                ToDraw = toDraw;
            }
        }
        static void  Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            GameLoop();
        }

        static void GameLoop()
        {
            BoardIndex[] positions = new BoardIndex[9];
            InitalizeIndexes(ref positions);
            bool playerOneTurn = true;
            do
            {
                System.Console.Clear();
                System.Console.WriteLine("Player 1: X, Player 2: O");
                System.Console.WriteLine(playerOneTurn ? "Player 1's turn." : "Player 2's turn.");
                GameBoard(positions);
                ProcessVictory(positions);
                ProcessTurn(ref positions, ref playerOneTurn);
            } while(true);
        }

        static void GameBoard(BoardIndex[] positions){
            System.Console.Write($"  {positions[0].ToDraw}  |  {positions[1].ToDraw}  |  {positions[2].ToDraw}  \n");
            System.Console.Write("-----|-----|------\n");
            System.Console.Write($"  {positions[3].ToDraw}  |  {positions[4].ToDraw}  |  {positions[5].ToDraw}  \n");
            System.Console.Write("-----|-----|------\n");
            System.Console.Write($"  {positions[6].ToDraw}  |  {positions[7].ToDraw}  |  {positions[8].ToDraw}  \n");
        }

        static void InitalizeIndexes(ref BoardIndex[] positions)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                char newChar = (char)('0' + i + 1);
                BoardIndex BoardSlot = new BoardIndex(i+1, false, newChar);
                positions[i] = BoardSlot;
            }
            System.Console.WriteLine(positions[0].Slot);
        }

        static void ProcessTurn(ref BoardIndex[] positions, ref bool playerOneTurn)
        {
                int chosenIdx = ReadPosition(positions);
                ProcessBoardState(ref positions, chosenIdx, playerOneTurn);
                playerOneTurn = !playerOneTurn;

        }

        static void ProcessBoardState(ref BoardIndex[] positions, int index, bool playerOneTurn)
        {
            if (playerOneTurn)
            {
                positions[index].Chosen = true;
                positions[index].ToDraw = 'X';
            } else
            {
                positions[index].Chosen = true;
                positions[index].ToDraw = 'O';
            }
        }

        //Reads the chosen position, returns the array index (Slot - 1)
        static int ReadPosition(BoardIndex[] positions)
        {
            int chosenSpace = -1;
            bool validInput = false;
            while(!validInput)
            {
                System.Console.Write("Please choose a valid space '1-9' or type 'quit': ");
                var chosenSpaceInput = Console.ReadLine();
                System.Console.WriteLine();
                if (chosenSpaceInput == "quit")
                {
                    System.Environment.Exit(0);
                }
                chosenSpace = String.IsNullOrEmpty(chosenSpaceInput) ? -1 : Convert.ToInt32(chosenSpaceInput);
                if (chosenSpace != -1 && chosenSpace <= positions.Length && !positions[chosenSpace-1].Chosen)
                {
                    validInput = true;
                }
                
            }
            
            return chosenSpace - 1;
        }

        static void ProcessVictory(BoardIndex[] positions)
        {
            bool freeSpaces = false;
            if (ProcessColumns(positions, out char winningChar))
            {
                if (winningChar == 'X')  {
                    System.Console.WriteLine("Player One victory!");
                    System.Environment.Exit(0);
                } else
                {
                    System.Console.WriteLine("Player Two victory!");
                    System.Environment.Exit(0);
                }
            }

            if (ProcessRows(positions, out winningChar))
            {
                if (winningChar == 'X')
                {
                    System.Console.WriteLine("Player One victory!");
                    System.Environment.Exit(0);
                } else
                {
                    System.Console.WriteLine("Player Two victory!");
                    System.Environment.Exit(0);
                }
            }

            if (ProcessDiagonals(positions, out winningChar))
            {
                if (winningChar == 'X')
                {
                    System.Console.WriteLine("Player One victory!");
                    System.Environment.Exit(0);
                } else
                {
                    System.Console.WriteLine("Player Two victory!");
                    System.Environment.Exit(0);
                }
            }

            foreach (BoardIndex Slot in positions)
            {
                if (Slot.Chosen == false)
                {
                    freeSpaces = true;
                }
            }
            if (!freeSpaces)
            {
                System.Console.WriteLine("The game was a draw!");
                System.Environment.Exit(0);
            }
        }
        static bool ProcessColumns(BoardIndex[] positions, out char winningChar)
        {
            winningChar = positions[0].ToDraw;
            if (positions[3].ToDraw == winningChar && positions[6].ToDraw == winningChar)
            {
                return true;
            }

            winningChar = positions[1].ToDraw;
            if (positions[4].ToDraw == winningChar && positions[7].ToDraw == winningChar)
            {
                return true;
            }

            winningChar = positions[2].ToDraw;
            if (positions[5].ToDraw == winningChar && positions[8].ToDraw == winningChar)
            {
                return true;
            }
            return false;
        }

        static bool ProcessRows(BoardIndex[] positions, out char winningChar)
        {
            winningChar = positions[0].ToDraw;
            if (positions[1].ToDraw == winningChar && positions[2].ToDraw == winningChar)
            {
                return true;
            }

            winningChar = positions[3].ToDraw;
            if (positions[4].ToDraw == winningChar && positions[5].ToDraw == winningChar)
            {
                return true;
            }

            winningChar = positions[6].ToDraw;
            if (positions[7].ToDraw == winningChar && positions[8].ToDraw == winningChar)
            {
                return true;
            }

            return false;
        }

        static bool ProcessDiagonals(BoardIndex[] positions, out char winningChar)
        {
            winningChar = positions[0].ToDraw;
            if (positions[4].ToDraw == winningChar && positions[8].ToDraw == winningChar)
            {
                return true;
            }

            winningChar = positions[2].ToDraw;
            if (positions[4].ToDraw == winningChar && positions[6].ToDraw == winningChar)
            {
                return true;
            }

            return false;
        }
    }
}
