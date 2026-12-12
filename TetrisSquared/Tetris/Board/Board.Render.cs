using TetrisSquared.UI;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private Render _render = new();
    private readonly Render?[]? _renders;

    public Render?[]? Renders { get => _renders; }

    private void RefreshRenderChain()
    {
        if (_renders is null)
            return;
        UpdateRender();
        Parent?.RefreshRenderChain();
    }

    private Render UpdateRender()
    {
        _render.Blocks = Level != 0 ? CompactBoard : CompactBlocks;
        _render.Level = Level;
        _render.Hold = _heldPiece?.CompactBlocks;
        _render.NextPieces = [.. _nextPieces.Select(piece => piece?.CompactBlocks)];
        _render.Name = Name;
        _render.IsDone = IsDone;
        _render.IsActive = !IsDone && _piece is { IsDone: true };
        _render.HoldAvailable = HoldAvailable;
        _render.ChunkSize = ChunkSize;
        _render.PiecePosition = _piecePosition;
        if (Parent is null && _render.IsDone) _action?.TriggerQuit();
        return _render;
    }

    private IBlock?[,] CombinedBlocks
    {
        get
        {
            IBlock?[,] combined = (IBlock?[,])Blocks.Clone();
            if (_piece is null || IsDone)
                return combined;

            OverlayPiece(combined, _piece.CombinedBlocks,
                new Vector2i(_piecePosition.X, _piecePosition.Y - _spawnHeight));
            return combined;
        }
    }

    private static void OverlayPiece(IBlock?[,] board, IBlock?[,] piece, Vector2i position)
    {
        for (int x = 0; x < piece.GetLength(0); x++)
        {
            for (int y = 0; y < piece.GetLength(1); y++)
            {
                int boardX = position.X + x;
                int boardY = position.Y + y;
                if (boardX < 0 || boardX >= board.GetLength(0) ||
                    boardY < 0 || boardY >= board.GetLength(1))
                    continue;

                if (piece[x, y] is { } block)
                    board[boardX, boardY] = block;
            }
        }
    }

    private IBlock?[,] CompactBoard
    {
        get
        {
            IBlock?[,] blocks = Blocks;
            (Vector2u size, Vector2u position) = GetCompactBounds(blocks);
            int width = size.X;
            int height = size.Y;
            int padding = LargestPiece;
            var destination = new IBlock?[width, height + padding];
            for (int x = 0; x < width; x++)
                for (int y = 0; y < height + padding; y++)
                    destination[x, y] = y < padding ? _oobBlock : blocks[position.X + x, position.Y + y - padding];

            if (_piece is not null && !IsDone)
                OverlayPiece(destination, _piece.CombinedBlocks,
                    new Vector2i(_piecePosition.X - position.X,
                        _piecePosition.Y - _spawnHeight - position.Y + padding));

            return destination;
        }
    }

    private ushort LargestPiece =>
        (ushort)_posiblePieces.SelectMany(x => new[]
        {
            x.Blocks.GetLength(0),
            x.Blocks.GetLength(1)
        }).Max();

    private IBlock?[,] CompactBlocks
    {
        get
        {
            IBlock?[,] combined = CombinedBlocks;
            (Vector2u size, Vector2u position) = GetCompactBounds(combined);

            var compacted = new IBlock?[size.X, size.Y];
            for (int x = 0; x < size.X; x++)
                for (int y = 0; y < size.Y; y++)
                    compacted[x, y] = combined[position.X + x, position.Y + y];
            return compacted;
        }
    }
}
