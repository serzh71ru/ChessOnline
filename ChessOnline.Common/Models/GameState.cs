using System;
using System.Text.Json.Serialization;

namespace ChessOnline.Common.Models
{
    public enum GameResult { None, WhiteWin, BlackWin, Draw }
    public enum MessageType
    {
        JoinQueue, GameFound, MakeMove, MoveAccepted, MoveRejected,
        GameStateUpdate, GameOver, Ping, Pong
    }

    public class Move
    {
        public BoardPosition From { get; set; }
        public BoardPosition To { get; set; }
        public Move(BoardPosition from, BoardPosition to)
        {
            From = from;
            To = to;
        }
    }

    [JsonSerializable(typeof(GameState))]

    public class GameState
    {
        public Guid GameId { get; set; } = Guid.NewGuid();
        public string WhitePlayer { get; set; } = "";
        public string BlackPlayer { get; set; } = "";
        public GameResult Result { get; set; } = GameResult.None;
        public bool IsActive { get; set; } = true;
        // Доска добавится позже в Этапе 5
    }

    [JsonSerializable(typeof(NetworkMessage))]
    public class NetworkMessage
    {
        public NetworkMessage(MessageType type)
        {
            Type = type;
        }

        public MessageType Type { get; set; }
        public string PlayerName { get; set; } = "";
        public GameState? GameState { get; set; }
        public Move? Move { get; set; }
        public string Data { get; set; } = "";
    }
}