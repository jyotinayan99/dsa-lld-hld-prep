namespace TicTacToe;

public enum GameState { NotStarted, InProgress, Won, Draw }

public class Game
{
      private readonly List<Player> _players = [];
      private readonly Board _board = new();
      private int _currentPlayerIndex = 0;

      public GameState State { get; private set; } = GameState.NotStarted;
      public Player CurrentPlayer => _players[_currentPlayerIndex];
      public Player? Winner { get; private set; }
      public void DisplayBoard() => _board.DisplayBoard();

      public void StartGame(IEnumerable<Player> players)
      {
            ArgumentNullException.ThrowIfNull(players);

            var playerList = players.ToList();

            if (playerList.Count != 2)
                  throw new ArgumentException(
                      "Exactly two players are required.", nameof(players));

            if (playerList.Select(p => p.Piece).Distinct().Count() != 2)
                  throw new ArgumentException(
                      "Players must have different pieces.", nameof(players));

            _players.Clear();
            _players.AddRange(playerList);

            _board.Reset();
            _currentPlayerIndex = 0;
            Winner = null;
            State = GameState.InProgress;
      }

      public bool MakeMove(int row, int column)
      {
            if (State != GameState.InProgress)
                  return false;

            if (!_board.ApplyMove(row, column, CurrentPlayer.Piece))
                  return false;

            if (_board.HasWinningLine(row, column))
            {
                  State = GameState.Won;
                  Winner = CurrentPlayer;
            }
            else if (_board.IsFull())
                  State = GameState.Draw;
            else
                  SwitchTurn();

            return true;
      }
      private void SwitchTurn() => _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;

}