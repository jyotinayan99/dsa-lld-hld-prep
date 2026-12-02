using TicTacToe;

var game = new Game();

var players = new List<Player>
{
    new("Player 1", PlayingPiece.X),
    new("Player 2", PlayingPiece.O)
};

game.StartGame(players);

Console.WriteLine("=== Tic-Tac-Toe ===");
Console.WriteLine("Enter row and column between 0 and 2.");

while (game.State == GameState.InProgress)
{
      Console.WriteLine();
      game.DisplayBoard();

      var player = game.CurrentPlayer;

      Console.WriteLine($"\n{player.Name}'s turn ({player.Piece})");
      Console.Write("Enter row and column: ");

      var input = Console.ReadLine();

      if (input is null)
            return;

      var parts = input.Split(
          ' ', StringSplitOptions.RemoveEmptyEntries);

      if (parts.Length != 2
          || !int.TryParse(parts[0], out int row)
          || !int.TryParse(parts[1], out int column))
      {
            Console.WriteLine("Invalid input. Example: 0 2");
            continue;
      }

      if (!game.MakeMove(row, column))
      {
            Console.WriteLine("Invalid move. Try again.");
            continue;
      }
}

Console.WriteLine("\n=== Final Board ===");
game.DisplayBoard();

if (game.State == GameState.Won)
{
      Console.WriteLine(
          $"\nWinner: {game.Winner!.Name} ({game.Winner.Piece})");
}
else if (game.State == GameState.Draw)
{
      Console.WriteLine("\nGame ended in a draw.");
}