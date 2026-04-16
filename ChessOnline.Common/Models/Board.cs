using System;
using System.Collections.Generic;
using System.Linq;

namespace ChessOnline.Common.Models
{
    public enum PieceType { None, Pawn, Rook, Knight, Bishop, Queen, King }
    public enum PieceColor { None, White, Black }

    public class BoardPosition
    {
        public int Row { get; set; }
        public int Col { get; set; }
        public BoardPosition(int row, int col) { Row = row; Col = col; }
    }

    public class Piece
    {
        public PieceType Type { get; set; }
        public PieceColor Color { get; set; }
        public bool HasMoved { get; set; }

        public Piece(PieceType type, PieceColor color)
        {
            Type = type;
            Color = color;
            HasMoved = false;
        }
    }

    public class ChessBoard
    {
        private Piece[,] _board = new Piece[8, 8];
        public BoardPosition? EnPassantTarget { get; private set; }
        public PieceColor CurrentTurn { get; private set; } = PieceColor.White;

        public ChessBoard()
        {
            InitializeBoard();
        }

        public Piece? GetPiece(int row, int col) => _board[row, col];
        public void SetPiece(int row, int col, Piece? piece) => _board[row, col] = piece;

        private void InitializeBoard()
        {
            for (int col = 0; col < 8; col++)
            {
                _board[1, col] = new Piece(PieceType.Pawn, PieceColor.White);
                _board[6, col] = new Piece(PieceType.Pawn, PieceColor.Black);
            }

            _board[0, 0] = new Piece(PieceType.Rook, PieceColor.White);  
            _board[0, 1] = new Piece(PieceType.Knight, PieceColor.White); 
            _board[0, 2] = new Piece(PieceType.Bishop, PieceColor.White);
            _board[0, 3] = new Piece(PieceType.King, PieceColor.White);
            _board[0, 4] = new Piece(PieceType.Queen, PieceColor.White);
            _board[0, 5] = new Piece(PieceType.Bishop, PieceColor.White);
            _board[0, 6] = new Piece(PieceType.Knight, PieceColor.White); 
            _board[0, 7] = new Piece(PieceType.Rook, PieceColor.White);  

            _board[7, 0] = new Piece(PieceType.Rook, PieceColor.Black);
            _board[7, 1] = new Piece(PieceType.Knight, PieceColor.Black);
            _board[7, 2] = new Piece(PieceType.Bishop, PieceColor.Black);
            _board[7, 3] = new Piece(PieceType.King, PieceColor.Black);
            _board[7, 4] = new Piece(PieceType.Queen, PieceColor.Black);
            _board[7, 5] = new Piece(PieceType.Bishop, PieceColor.Black);
            _board[7, 6] = new Piece(PieceType.Knight, PieceColor.Black);
            _board[7, 7] = new Piece(PieceType.Rook, PieceColor.Black);
        }

        private Piece ParsePiece(string notation, PieceColor color)
        {
            return notation.ToUpper() switch
            {
                "P" => new Piece(PieceType.Pawn, color),
                "R" => new Piece(PieceType.Rook, color),
                "N" => new Piece(PieceType.Knight, color),
                "B" => new Piece(PieceType.Bishop, color),
                "Q" => new Piece(PieceType.Queen, color),
                "K" => new Piece(PieceType.King, color),
                _ => null!
            };
        }

        public Piece[,] GetBoardArray() => (Piece[,])_board.Clone();

        public List<Move> GetLegalMoves(BoardPosition from)
        {
            var piece = GetPiece(from.Row, from.Col);
            if (piece == null || piece.Color != CurrentTurn)
                return new List<Move>();

            return piece.Type switch
            {
                PieceType.Pawn => GetPawnMoves(from),
                PieceType.Rook => GetRookMoves(from),
                PieceType.Knight => GetKnightMoves(from),
                PieceType.Bishop => GetBishopMoves(from),
                PieceType.Queen => GetQueenMoves(from),
                PieceType.King => GetKingMoves(from),
                _ => new List<Move>()
            };
        }

        private List<Move> GetPawnMoves(BoardPosition from)
        {
            var moves = new List<Move>();
            var direction = CurrentTurn == PieceColor.White ? -1 : 1;

            var nextRow = from.Row + direction;
            if (nextRow >= 0 && nextRow < 8 && GetPiece(nextRow, from.Col) == null)
                moves.Add(new Move(from, new BoardPosition(nextRow, from.Col)));

            return moves;
        }

        private List<Move> GetRookMoves(BoardPosition from)
        {
            return GetSlidingMoves(from, new[] { (0, 1), (0, -1), (1, 0), (-1, 0) });
        }

        private List<Move> GetSlidingMoves(BoardPosition from, (int, int)[] directions)
        {
            var moves = new List<Move>();
            foreach (var (dRow, dCol) in directions)
            {
                for (int i = 1; i < 8; i++)
                {
                    var targetRow = from.Row + i * dRow;
                    var targetCol = from.Col + i * dCol;

                    if (targetRow < 0 || targetRow >= 8 || targetCol < 0 || targetCol >= 8)
                        break;

                    var targetPiece = GetPiece(targetRow, targetCol);
                    if (targetPiece == null)
                        moves.Add(new Move(from, new BoardPosition(targetRow, targetCol)));
                    else
                    {
                        if (targetPiece.Color != CurrentTurn)
                            moves.Add(new Move(from, new BoardPosition(targetRow, targetCol)));
                        break;
                    }
                }
            }
            return moves;
        }

        private List<Move> GetKnightMoves(BoardPosition from)
        {
            var moves = new List<Move>();
            var knightMoves = new[] { (2, 1), (2, -1), (-2, 1), (-2, -1), (1, 2), (1, -2), (-1, 2), (-1, -2) };

            foreach (var (dRow, dCol) in knightMoves)
            {
                var target = new BoardPosition(from.Row + dRow, from.Col + dCol);
                if (target.Row >= 0 && target.Row < 8 && target.Col >= 0 && target.Col < 8)
                {
                    var piece = GetPiece(target.Row, target.Col);
                    if (piece == null || piece.Color != CurrentTurn)
                        moves.Add(new Move(from, target));
                }
            }
            return moves;
        }

        private List<Move> GetBishopMoves(BoardPosition from) =>
            GetSlidingMoves(from, new[] { (1, 1), (1, -1), (-1, 1), (-1, -1) });

        private List<Move> GetQueenMoves(BoardPosition from) =>
            GetRookMoves(from).Concat(GetBishopMoves(from)).ToList();

        private List<Move> GetKingMoves(BoardPosition from)
        {
            var moves = new List<Move>();
            var directions = new[] { (1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1) };

            foreach (var (dRow, dCol) in directions)
            {
                var target = new BoardPosition(from.Row + dRow, from.Col + dCol);
                if (target.Row >= 0 && target.Row < 8 && target.Col >= 0 && target.Col < 8)
                {
                    var piece = GetPiece(target.Row, target.Col);
                    if (piece == null || piece.Color != CurrentTurn)
                        moves.Add(new Move(from, target));
                }
            }
            return moves;
        }

        public bool MakeSimpleMove(Move move)
        {
            var piece = GetPiece(move.From.Row, move.From.Col);
            if (piece == null || piece.Color != CurrentTurn) return false;

            SetPiece(move.To.Row, move.To.Col, piece);
            SetPiece(move.From.Row, move.From.Col, null);
            piece.HasMoved = true;

            CurrentTurn = CurrentTurn == PieceColor.White ? PieceColor.Black : PieceColor.White;
            return true;
        }

        public ChessBoard Clone()
        {
            var clone = new ChessBoard();
            Array.Copy(_board, clone._board, _board.Length);
            clone.CurrentTurn = CurrentTurn;
            return clone;
        }
    }
}