using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ChessOnline.Client.Models;
using ChessOnline.Common.Models;

namespace ChessOnline.Client.Views
{
    public partial class MainWindow : Window
    {
        private GameClient? client;
        private readonly ChessBoard _board = new ChessBoard();
        private BoardPosition? _selectedPos;

        public MainWindow()
        {
            InitializeComponent();
            client = new GameClient();
            client.MessageReceived += Client_MessageReceived;
            DrawBoard();
        }

        private void DrawBoard()
        {
            BoardCanvas.Children.Clear();
            const double cellSize = 55;

            for (int row = 0; row < 8; row++)
            {
                for (int col = 0; col < 8; col++)
                {
                    var cellRect = new Rectangle
                    {
                        Width = cellSize,
                        Height = cellSize,
                        Fill = ((row + col) % 2 == 0) ? Brushes.Beige : Brushes.SaddleBrown,
                        Stroke = Brushes.Gray,
                        StrokeThickness = 0.5
                    };

                    cellRect.Tag = new BoardPosition(row, col);
                    cellRect.MouseLeftButtonDown += Cell_Click;

                    Canvas.SetLeft(cellRect, col * cellSize);
                    Canvas.SetTop(cellRect, row * cellSize);
                    BoardCanvas.Children.Add(cellRect);

                    var piece = _board.GetPiece(row, col);
                    if (piece != null)
                    {
                        var pieceImage = new Image
                        {
                            Source = LoadPieceImage(piece),
                            Width = cellSize * 0.85,
                            Height = cellSize * 0.85
                        };

                        Canvas.SetLeft(pieceImage, col * cellSize + cellSize * 0.075);
                        Canvas.SetTop(pieceImage, row * cellSize + cellSize * 0.075);
                        BoardCanvas.Children.Add(pieceImage);
                    }
                }
            }

            StatusLabel.Text = "Шахматная доска готова! Кликайте клетки.";
        }

        private BitmapImage LoadPieceImage(Piece piece)
        {
            string color = piece.Color == PieceColor.White ? "w" : "b";
            string type = piece.Type switch
            {
                PieceType.Pawn => "P",
                PieceType.Rook => "R",
                PieceType.Knight => "N",
                PieceType.Bishop => "B",
                PieceType.Queen => "Q",
                PieceType.King => "K",
                _ => "P"
            };

            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri($"pack://application:,,,/Assets/{color}{type}.png", UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                return bitmap;
            }
            catch (Exception ex)
            {
                StatusLabel.Text += $" | Нет {color}{type}.png";
                return CreateColorSquare(piece);
            }
        }

        private BitmapImage CreateColorSquare(Piece piece)
        {
            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri("pack://siteoforigin:,,,/dummy.png");
            bitmap.EndInit();
            return bitmap;
        }

        private void Cell_Click(object sender, MouseButtonEventArgs e)
        {
            foreach (Rectangle r in BoardCanvas.Children.OfType<Rectangle>())
                r.StrokeThickness = 0.5;

            if (sender is Rectangle rect && rect.Tag is BoardPosition pos)
            {
                _selectedPos = pos;
                rect.Stroke = Brushes.Red;
                rect.StrokeThickness = 4;

                var piece = _board.GetPiece(pos.Row, pos.Col);
                var moves = piece != null ? _board.GetLegalMoves(pos) : new();

                StatusLabel.Text = $"[{pos.Row},{pos.Col}] {piece?.Type} | Ходов: {moves.Count}";
            }
        }

        private async void OnConnect(object sender, RoutedEventArgs e)
        {
            StatusLabel.Text = "Подключение к серверу...";
            if (await client!.ConnectAsync())
            {
                StatusLabel.Text = "Подключен к серверу!";
            }
            else
            {
                StatusLabel.Text = "Ошибка подключения";
            }
        }

        private async void OnPlay(object sender, RoutedEventArgs e)
        {
            StatusLabel.Text = "Поиск соперника...";
            await client!.JoinQueueAsync(NameTextBox.Text);
        }

        private void Client_MessageReceived(NetworkMessage message)
        {
            Dispatcher.Invoke(() =>
            {
                StatusLabel.Text = $"{message.Type} | Игра ID: {message.GameState?.GameId}";
            });
        }
    }
}