using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace TetrisSquared.Tetris;

public sealed partial class Board
{
    private readonly IBlock _emptyBlock;
    private readonly IBlock _oobBlock;
    private Board? _piece;
    private readonly Dictionary<Rotation, IBlock?[,]> _blocks;
    private readonly IBlock?[,] _playfield;
    private readonly int _spawnHeight;
    private readonly Board?[] _nextPieces;
    private readonly Board? _hold;
    private readonly IPiece[] _posiblePieces;

    private Rotation _rotation;
    private Board? _heldPiece;
    private Vector2i _piecePosition;
    private bool _holdAvailable = true;
    private UI.Actions? _action;
    private readonly Stopwatch _timer = Stopwatch.StartNew();
    
    private Board(
        IPiece[] posiblePieces,
        IPiece piece,
        ushort level,
        IBlock emptyBlock,
        IBlock oobBlock,
        ushort nextPiecesCount,
        float  gravityStrength, 
        Render?[]? renders)
    {
        var resizedPiece = ResizePiece(piece, level, emptyBlock, oobBlock);

        _posiblePieces = posiblePieces;
        _emptyBlock = emptyBlock;
        _oobBlock = oobBlock;
        GravityStrength = gravityStrength;
        Level = level;
        
        IsDone = level == 0;
        _nextPieces = new Board?[nextPiecesCount];

        Name = resizedPiece.Name;
        _rotation = Rotation.Deg0;
        _blocks = CreateRotations(resizedPiece.Blocks, resizedPiece.RotatePoint);
        _spawnHeight = level == 0 ? 0 : checked(
            posiblePieces.Select(shape => Math.Max(shape.Blocks.GetLength(0), shape.Blocks.GetLength(1)))
                .DefaultIfEmpty(0).Max() * ResizeMultiplier((ushort)(level - 1)));
        _playfield = CreatePlayfield();
        _renders =  renders;
        _renders[level] = _render;
        
    }

    public Board(
        IPiece[] posiblePieces,
        IPiece piece,
        ushort level,
        IBlock emptyBlock,
        IBlock oobBlock,
        ushort nextPiecesCount,
        float gravityStrength,
        UI.Actions action) : 
        this(
            posiblePieces,
            piece,
            level,
            emptyBlock,
            oobBlock,
            nextPiecesCount,
            gravityStrength,
            new Render?[level + 1]
        ) => _action = action;


    public string Name { get; }

    public bool IsDone { get; private set; }

    public bool HoldAvailable => _holdAvailable;

    public Board? Parent { get; private init; }

    private ushort Level { get; }
    public float GravityStrength { get; }
    
    public Render?[]? Renders { get => _renders; }

    public ushort ChunkSize => Level == 0 ? (ushort)1 : ResizeMultiplier((ushort)(Level - 1));

    internal Board Piece
    {
        get
        {
            if (_piece is null)
            {
                _piece = CreatePiece();
                _holdAvailable = true;
                _piecePosition = GetSpawnPosition(_piece);
                if (_piece.Level == 0) _piece.RefreshRenderChain();
            }

            return _piece;
        }
    }

    internal Rotation Rotation
    {
        get => _rotation;
        set => _rotation = (Rotation)(((int)value % 4 + 4) % 4);
    }

    
    public Vector2u Size => new(Blocks.GetLength(0), Blocks.GetLength(1));

    internal IBlock?[,] Blocks => _blocks[Rotation];

    internal IBlock? this[int x, int y] => Blocks[x, y];
    internal IBlock? this[Vector2u position] =>
        this[position.X, position.Y];
}
