using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Text;
using ChessOnline.Common.Models;
using ChessOnline.Common.Serialization;
using System.Text.Json.Serialization;

namespace ChessOnline.Client.Models
{
	public class GameClient
	{
		private TcpClient? _client;
		private NetworkStream? _stream;

		public event Action<NetworkMessage>? MessageReceived;
		public string? CurrentPlayer { get; private set; }

		public async Task<bool> ConnectAsync(string host = "127.0.0.1", int port = 8080)
		{
			try
			{
				_client = new TcpClient();
				await _client.ConnectAsync(host, port);
				_stream = _client.GetStream();

				_ = Task.Run(ReceiveLoop);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public async Task JoinQueueAsync(string playerName)
		{
			CurrentPlayer = playerName;
			var message = new NetworkMessage(MessageType.JoinQueue)
			{
				PlayerName = playerName
			};
			await SendAsync(message);
		}

		private async Task ReceiveLoop()
		{
			var buffer = new byte[4096];
			while (_client?.Connected == true)
			{
				try
				{
					var bytes = await _stream!.ReadAsync(buffer, 0, 4);
					if (bytes == 0) break;

					var length = BitConverter.ToInt32(buffer, 0);
					bytes = await _stream.ReadAsync(buffer, 0, length);

					var message = BoardSerializer.DeserializeNetworkMessage(
						buffer.AsSpan(0, bytes).ToArray());

					MessageReceived?.Invoke(message);
				}
				catch { break; }
			}
		}

		private async Task SendAsync(NetworkMessage message)
		{
			if (_stream == null) return;

			var data = BoardSerializer.SerializeNetworkMessage(message);
			var lengthBytes = BitConverter.GetBytes(data.Length);
			var fullMessage = lengthBytes.Concat(data).ToArray();

			await _stream.WriteAsync(fullMessage);
		}

		public void Disconnect()
		{
			_client?.Close();
			_stream?.Close();
		}
	}
}