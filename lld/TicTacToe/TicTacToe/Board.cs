namespace TicTacToe;

public enum PlayingPiece { O, X };

public class Board
{
      private const int Size = 3;
      private readonly PlayingPiece?[,] _cells = new PlayingPiece?[Size, Size];

      internal bool IsFull() => !_cells.Cast<PlayingPiece?>().Any(cell => cell == null);

      internal bool ApplyMove(int row, int column, PlayingPiece piece)
      {
            if (!IsValidMove(row, column))
                  return false;
            _cells[row, column] = piece;
            return true;
      }

      internal bool HasWinningLine(int row, int column)
      {
            var piece = _cells[row, column];
            if (piece == null)
                  return false;

            bool rowWin = Enumerable.Range(0, Size).All(c => _cells[row, c] == piece);
            bool colWin = Enumerable.Range(0, Size).All(r => _cells[r, column] == piece);
            bool mainDiagWin = row == column && Enumerable.Range(0, Size).All(i => _cells[i, i] == piece);
            bool antiDiagWin = row + column == Size - 1 && Enumerable.Range(0, Size).All(i => _cells[i, Size - 1 - i] == piece);

            return rowWin || colWin || mainDiagWin || antiDiagWin;
      }

      internal bool IsValidMove(int row, int column) => (
            row >= 0
            && column >= 0
            && row < Size
            && column < Size
            && _cells[row, column] == null);

      internal void DisplayBoard()
      {
            for (int r = 0; r < Size; r++)
            {
                  for (int c = 0; c < Size; c++)
                  {
                        string symbol = _cells[r, c]?.ToString() ?? " ";
                        Console.Write(c < Size - 1 ? $" {symbol} |" : $" {symbol} ");
                  }
                  Console.WriteLine();
                  if (r < Size - 1)
                        Console.WriteLine(new string('-', Size * 4 - 1));
            }
      }

      internal void Reset() => Array.Clear(_cells);
}