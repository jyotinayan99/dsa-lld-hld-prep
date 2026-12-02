namespace TicTacToe;

public class Player(string name, PlayingPiece piece)
{
      public Guid Id { get; } = Guid.NewGuid();
      public string Name { get; } = name;
      public PlayingPiece Piece { get; } = piece;
}