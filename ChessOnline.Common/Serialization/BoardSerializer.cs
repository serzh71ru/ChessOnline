using System;
using System.Buffers.Binary;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using ChessOnline.Common.Models;

namespace ChessOnline.Common.Serialization
{
	public class BoardPositionJsonConverter : JsonConverter<BoardPosition>
	{
		public override BoardPosition? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			if (reader.TokenType != JsonTokenType.StartObject) return null;

			int row = 0, col = 0;
			while (reader.Read())
			{
				if (reader.TokenType == JsonTokenType.EndObject)
					return new BoardPosition(row, col);

				if (reader.TokenType == JsonTokenType.PropertyName)
				{
					var prop = reader.GetString();
					reader.Read();
					if (prop == "row") row = reader.GetInt32();
					if (prop == "col") col = reader.GetInt32();
				}
			}
			return null;
		}

		public override void Write(Utf8JsonWriter writer, BoardPosition value, JsonSerializerOptions options)
		{
			writer.WriteStartObject(); // ✅ Правильно!
			writer.WriteNumber("row", value.Row);
			writer.WriteNumber("col", value.Col);
			writer.WriteEndObject();   // ✅ Правильно!
		}
	}

	public class PieceJsonConverter : JsonConverter<Piece>
	{
		public override Piece? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			if (reader.TokenType != JsonTokenType.StartObject) return null;

			PieceType type = PieceType.None;
			PieceColor color = PieceColor.None;
			bool hasMoved = false;

			while (reader.Read())
			{
				if (reader.TokenType == JsonTokenType.EndObject)
					return new Piece(type, color) { HasMoved = hasMoved };

				if (reader.TokenType == JsonTokenType.PropertyName)
				{
					var prop = reader.GetString();
					reader.Read();
					switch (prop)
					{
						case "type": type = (PieceType)reader.GetInt32(); break;
						case "color": color = (PieceColor)reader.GetInt32(); break;
						case "hasMoved": hasMoved = reader.GetBoolean(); break;
					}
				}
			}
			return null;
		}

		public override void Write(Utf8JsonWriter writer, Piece value, JsonSerializerOptions options)
		{
			writer.WriteStartObject(); // ✅ Правильно!
			writer.WriteNumber("type", (int)value.Type);
			writer.WriteNumber("color", (int)value.Color);
			writer.WriteBoolean("hasMoved", value.HasMoved);
			writer.WriteEndObject();   // ✅ Правильно!
		}
	}

	public static class BoardSerializer
	{
		private static readonly JsonSerializerOptions _options = new()
		{
			PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
			WriteIndented = false,
			Converters = { new BoardPositionJsonConverter(), new PieceJsonConverter() }
		};

		public static byte[] SerializeGameState(GameState gameState)
		{
			var simpleState = new
			{
				gameState.GameId,
				gameState.WhitePlayer,
				gameState.BlackPlayer,
				gameState.Result,
				gameState.IsActive
			};

			var json = JsonSerializer.Serialize(simpleState, _options);
			return Encoding.UTF8.GetBytes(json);
		}

		public static GameState DeserializeGameState(byte[] data)
		{
			var json = Encoding.UTF8.GetString(data);
			var simpleState = JsonSerializer.Deserialize<SimpleGameState>(json, _options);

			return new GameState
			{
				GameId = simpleState.GameId,
				WhitePlayer = simpleState.WhitePlayer,
				BlackPlayer = simpleState.BlackPlayer,
				Result = simpleState.Result,
				IsActive = simpleState.IsActive
			};
		}

		public static byte[] SerializeNetworkMessage(NetworkMessage message)
		{
			var json = JsonSerializer.Serialize(message, _options);
			return Encoding.UTF8.GetBytes(json);
		}

		public static NetworkMessage DeserializeNetworkMessage(byte[] data)
		{
			var json = Encoding.UTF8.GetString(data);
			return JsonSerializer.Deserialize<NetworkMessage>(json, _options)!;
		}

		private class SimpleGameState
		{
			public Guid GameId { get; set; }
			public string WhitePlayer { get; set; } = "";
			public string BlackPlayer { get; set; } = "";
			public GameResult Result { get; set; }
			public bool IsActive { get; set; }
		}
	}
}