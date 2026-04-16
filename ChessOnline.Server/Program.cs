using System;
using System.Net;
using System.Text.Json.Serialization;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using ChessOnline.Common.Models;
using ChessOnline.Common.Serialization;

namespace ChessOnline.Server
{
    class Program
    {
        private static readonly ConcurrentDictionary<Guid, GameState> _games = new();
        private static readonly ConcurrentQueue<string> _waitingPlayers = new();

        static async Task Main(string[] args)
        {
            var listener = new TcpListener(IPAddress.Any, 8080);
            listener.Start();
            Console.WriteLine("🎮 Сервер запущен на порту 8080");

            while (true)
            {
                var client = await listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClient(client));
            }
        }

        static async Task HandleClient(TcpClient client)
        {
            var stream = client.GetStream();
            var buffer = new byte[4096];

            try
            {
                while (client.Connected)
                {
                    var bytesRead = await stream.ReadAsync(buffer, 0, 4);
                    if (bytesRead == 0) break;

                    var length = BitConverter.ToInt32(buffer, 0);
                    bytesRead = await stream.ReadAsync(buffer, 0, length);

                    var message = BoardSerializer.DeserializeNetworkMessage(
                        buffer.AsSpan(0, bytesRead).ToArray());

                    await ProcessMessage(client, message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Клиент отключился: {ex.Message}");
            }
            finally
            {
                client.Close();
            }
        }

        static async Task ProcessMessage(TcpClient client, NetworkMessage message)
        {
            switch (message.Type)
            {
                case MessageType.JoinQueue:
                    Console.WriteLine($"👤 Игрок {message.PlayerName} в очереди");
                    _waitingPlayers.Enqueue(message.PlayerName);

                    // Простой матчинг: 2 игрока = игра
                    if (_waitingPlayers.Count >= 2)
                    {
                        if (_waitingPlayers.TryDequeue(out var white) &&
                            _waitingPlayers.TryDequeue(out var black))
                        {
                            var game = new GameState
                            {
                                WhitePlayer = white,
                                BlackPlayer = black
                            };
                            _games[game.GameId] = game;

                            // Отправляем игрокам инфу об игре
                            await SendMessage(client, new NetworkMessage(MessageType.GameFound)
                            {
                                GameState = game,
                                Data = white == message.PlayerName ? "white" : "black"
                            });
                        }
                    }
                    break;
            }
        }

        static async Task SendMessage(TcpClient client, NetworkMessage message)
        {
            try
            {
                var data = BoardSerializer.SerializeNetworkMessage(message);
                var lengthBytes = BitConverter.GetBytes(data.Length);
                var fullMessage = lengthBytes.Concat(data).ToArray();

                await client.GetStream().WriteAsync(fullMessage);
            }
            catch { }
        }
    }
}
