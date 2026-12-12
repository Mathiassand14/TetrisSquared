using System.Diagnostics;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private readonly Stopwatch _timer = Stopwatch.StartNew();
    private double _gravityProgress = 0;

    public float GravityStrength { get; }

    public void Update(bool paused = false)
    {
        double elapsedTime = _timer.Elapsed.TotalSeconds;
        _timer.Restart();
        if (paused)
            return;
        Gravity(elapsedTime);
    }

    private void Gravity(double elapsedTime)
    {
        if (IsDone)
            return;

        Board piece = Piece;
        if (piece.IsDone)
        { 
            _gravityProgress += GravityStrength * elapsedTime * ChunkSize;
            ushort blocksToMove = (ushort)_gravityProgress;
            _gravityProgress %= 1;
            if (blocksToMove == 0 || TryMove(new Vector2i(0, 1), blocksToMove, true)) 
                return;
            TryPlacePiece();
            _gravityProgress = 0;
        }
        else piece.Gravity(elapsedTime);
    }
}
