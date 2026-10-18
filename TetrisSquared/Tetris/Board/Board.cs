using System;
using System.Collections.Generic;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private readonly IBlock _emptyBlock;
    private readonly IBlock _oobBlock;
    private readonly ushort _level;
    private readonly Board _piece;
    private readonly Dictionary<Rotation, IBlock?[,]> _blocks;
    private readonly Board?[] _nextPieces;
    private readonly Board? _hold;
    private readonly IPiece[] _posiblePieces;

    private Rotation _rotation;
    private Board? _heldPiece;
    private Vector2u _piecePosition;

    public Board(
        IPiece[] posiblePieces,
        IPiece piece,
        ushort level,
        IBlock emptyBlock,
        IBlock oobBlock,
        ushort nextPiecesCount)
    {
        var resizedPiece = ResizePiece(piece, level, emptyBlock, oobBlock);

        _posiblePieces = posiblePieces;
        _emptyBlock = emptyBlock;
        _oobBlock = oobBlock;
        _level = level;
        _nextPieces = new Board?[nextPiecesCount];

        Name = resizedPiece.Name;
        _rotation = Rotation.Deg0;
        _blocks = CreateRotations(resizedPiece.Blocks, resizedPiece.RotatePoint);
    }

    public string Name { get; }
    public ushort Level => _level;

    internal Rotation Rotation
    {
        get => _rotation;
        set => _rotation = (Rotation)(((int)value % 4 + 4) % 4);
    }

    
    public Vector2u Size => new(Blocks.GetLength(0), Blocks.GetLength(1));

    public IBlock?[,] Blocks => _blocks[Rotation];

    public IBlock? this[int x, int y] => Blocks[x, y];
    public IBlock? this[Vector2u position] =>
        this[position.X, position.Y];
}
