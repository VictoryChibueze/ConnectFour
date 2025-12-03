namespace ConnectFour;

public class GameState
{
    public enum WinState
    {
        No_Winner,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    // Track consecutive wins for each player (additional feature)
    public int Player1Wins { get; private set; } = 0;
    public int Player2Wins { get; private set; } = 0;

    public int PlayerTurn => TheBoard.Count(x => x != 0) % 2 + 1;

    public int CurrentTurn => TheBoard.Count(x => x != 0);

    public List<int> TheBoard { get; private set; } = new List<int>(new int[42]);

    private static readonly List<int[]> WinningPlaces;

    static GameState()
    {
        WinningPlaces = CalculateWinningPlaces();
    }

    private static List<int[]> CalculateWinningPlaces()
    {
        var places = new List<int[]>();

        // Horizontal wins
        for (int row = 0; row < 6; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                places.Add(new int[]
                {
                    row * 7 + col,
                    row * 7 + col + 1,
                    row * 7 + col + 2,
                    row * 7 + col + 3
                });
            }
        }

        // Vertical wins
        for (int col = 0; col < 7; col++)
        {
            for (int row = 0; row < 3; row++)
            {
                places.Add(new int[]
                {
                    row * 7 + col,
                    (row + 1) * 7 + col,
                    (row + 2) * 7 + col,
                    (row + 3) * 7 + col
                });
            }
        }

        // Diagonal wins (bottom-left to top-right)
        for (int row = 0; row < 3; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                places.Add(new int[]
                {
                    row * 7 + col,
                    (row + 1) * 7 + col + 1,
                    (row + 2) * 7 + col + 2,
                    (row + 3) * 7 + col + 3
                });
            }
        }

        // Diagonal wins (top-left to bottom-right)
        for (int row = 3; row < 6; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                places.Add(new int[]
                {
                    row * 7 + col,
                    (row - 1) * 7 + col + 1,
                    (row - 2) * 7 + col + 2,
                    (row - 3) * 7 + col + 3
                });
            }
        }

        return places;
    }

    public WinState CheckForWin()
    {
        if (CurrentTurn < 7) return WinState.No_Winner;

        foreach (var combo in WinningPlaces)
        {
            var values = combo.Select(i => TheBoard[i]).ToArray();
            if (values[0] != 0 && values.All(v => v == values[0]))
            {
                var winner = values[0] == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;

                // Update consecutive wins counter
                if (winner == WinState.Player1_Wins)
                    Player1Wins++;
                else
                    Player2Wins++;

                return winner;
            }
        }

        if (CurrentTurn == 42) return WinState.Tie;

        return WinState.No_Winner;
    }

    public int PlayPiece(int column)
    {
        if (column < 0 || column > 6)
            throw new ArgumentException("Column must be between 0 and 6");

        // Find the lowest empty row in the column
        for (int row = 5; row >= 0; row--)
        {
            int position = row * 7 + column;
            if (TheBoard[position] == 0)
            {
                TheBoard[position] = PlayerTurn;
                return ConvertLandingSpotToRow(position);
            }
        }

        throw new ArgumentException("Column is full");
    }

    public void ResetBoard()
    {
        TheBoard = new List<int>(new int[42]);
    }

    // Reset scores (for complete game reset)
    public void ResetScores()
    {
        Player1Wins = 0;
        Player2Wins = 0;
    }

    private int ConvertLandingSpotToRow(int position)
    {
        return position / 7 + 1;
    }
}
