using PackageHelper;
using Server.GameLogic;
using System.Net.Sockets;
using System.Net;
using System.Text.Json;

using static PackageHelper.Package;
using static PackageHelper.Command;
using static PackageHelper.PackageFullness;
using static PackageHelper.QueryType;
using System.Text;

namespace Client
{
	public class PlayerClient
	{
		private readonly Socket _socket = new(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

		private readonly Player _player = new Player() { Id = Guid.NewGuid() };
		private bool _gameStarted;
		private readonly IPAddress _ip = new IPAddress(new byte[] { 127, 0, 0, 1 });
		private readonly int _port = 5000;

		public Player Player => _player;
		public GameInfo GameInfo;

		public delegate void TurnHandler(GameInfo gameInfo);
		public delegate void MessageHandler(string message);

		public TurnHandler OnTurn { get; set; }
		public MessageHandler MessageReceived { get; set; }
		public TurnHandler GameOver { get; set; }

		public async Task<bool> JoinGame(string playerName)
		{
			try
			{
				await _socket.ConnectAsync(_ip, _port);
				_player.Name = playerName;
				var connection = JsonSerializer.SerializeToUtf8Bytes(_player);

				var package = new PackageBuilder(connection.Length)
					.WithCommand(Join)
					.WithFullness(Full)
					.WithQueryType(Request)
					.WithContent(connection)
					.Build();

				await _socket.SendAsync(package, SocketFlags.None);
				var content = await GetFullContent(_socket);
				var joinSuccess = JsonSerializer.Deserialize<bool>(content.Body);
				return joinSuccess;
			}			
			catch (Exception e)
			{
				Console.WriteLine(e.ToString());
				return false;
			}
			finally
			{
				Task.Run(Listen);
			}
		}

		private async Task Listen()
		{
			do
			{
				var content = await GetFullContent(_socket);

				if (IsPost(content.Command!))
				{
					var gameInfo = JsonSerializer.Deserialize<GameInfo>(content.Body); // Получаем информацию о GameInfo
					GameInfo = gameInfo;

					if (gameInfo!.IsGameOver)
					{
						if (gameInfo.IsPlayerLoser)
						{
							MessageReceived.Invoke("Вы проиграли");
                        }
						else if (gameInfo.IsPlayerWinner)
						{
							MessageReceived.Invoke("Вы выиграли");
							_player.Balance += gameInfo.Bet * 2;
						}
						else if (gameInfo.IsTie)
						{
							MessageReceived.Invoke("Ничья");
							_player.Balance += gameInfo.Bet;
						}

						GameOver.Invoke(gameInfo);
					}

					else
					{
						OnTurn.Invoke(gameInfo);
					}

					if (!_gameStarted)
					{
						_gameStarted = true;
					}
				}

				else if (IsMessage(content.Command!))
				{
					var message = Encoding.UTF8.GetString(content.Body!);
					MessageReceived.Invoke(message);
				}

			} while (_socket.Connected);
		}

		public async Task ReportMakeBet(int bet)
		{
			if (!_socket.Connected)
				throw new Exception();
			
			_player.Balance -= bet;

			var moveInfo = JsonSerializer.SerializeToUtf8Bytes(new MoveInfo()
			{
				Player = _player,
				Bet = bet
			});

			var packages = GetPackages(moveInfo, MakeBet, Request);
			foreach (var package in packages)
				await _socket.SendAsync(package, SocketFlags.None);
		}

		public async Task ReportTakeCard()
		{
			if (!_socket.Connected) 
				throw new Exception();

			var moveInfo = JsonSerializer.SerializeToUtf8Bytes(new MoveInfo()
			{
				Player = _player,
				IsTakingCard = true
			});

			var packages = GetPackages(moveInfo, TakeCard, Request);
			foreach (var package in packages)
				await _socket.SendAsync(package, SocketFlags.None);
		}

		public async Task ReportKeepingCards()
		{
			if (!_socket.Connected)
				throw new Exception("Internet connection error");
			
			var moveInfo = JsonSerializer.SerializeToUtf8Bytes(new MoveInfo()
			{
				Player = _player,
				IsKeepingCards = true
			});

			var packages = GetPackages(moveInfo, KeepCards, Request);
			foreach (var package in packages)
				await _socket.SendAsync(package, SocketFlags.None);
		}

		public async Task Exit()
		{
			if (!_socket.Connected)
				throw new Exception("Internet connection error");

			var moveInfo = JsonSerializer.SerializeToUtf8Bytes(new MoveInfo()
			{
				Player = _player,
				LeftGame = true,
			});

			var packages = GetPackages(moveInfo, Bye, Request);
			foreach (var package in packages)
				await _socket.SendAsync(package, SocketFlags.None);

			await _socket.DisconnectAsync(false);
			_socket.Dispose();
		}
	}
}