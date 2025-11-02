using PackageHelper;
using Server.GameLogic;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using static PackageHelper.Package;

namespace Server
{
	public class TCPServer
	{
		private readonly Socket _listener;
        private const int MaxTimeout = 5 * 60 * 1000;
        private readonly Game game;

		private readonly IPAddress _ip = new IPAddress(new byte[] { 127, 0, 0, 1 });
		private readonly int _port = 5000;

		public TCPServer()
		{
			_listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
			_listener.Bind(new IPEndPoint(_ip, _port));

			game = new Game();
		}

		public async Task RunServerAsync()
		{
			try
			{
				_listener.Listen();
				Console.WriteLine("...Сервер запущен...");
				do
				{
					var clientSocket = await _listener.AcceptAsync();

					_ = Task.Run(
						async () =>
							await ProcessClientAsync(clientSocket));

				} while (true);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
			}
			finally
			{
				_listener.Close();
				Console.WriteLine("...Сервер завершил работу...");
			}
		}

		async Task ProcessClientAsync(Socket socket)
		{
			try
			{
				socket.ReceiveTimeout = MaxTimeout;
				socket.SendTimeout = MaxTimeout;


				var received = await GetFullContent(socket);
				if (!IsJoin(received.Command!))
				{
					throw new Exception("Unexpected command");
				}
				else if (IsJoin(received.Command!))
				{
					await JoinToGame(JsonSerializer.Deserialize<Player>(received.Body)!, socket);
				}

				await ListenSocketInLoopAsync(socket);
			}
			catch
			{
				await DeletePlayerFromGame(socket);
				await socket.DisconnectAsync(false);
			}
		}

		async Task ListenSocketInLoopAsync(Socket socket)
		{
			while (socket.Connected)
			{
				ReceivedData received;
				try
				{
					received = await GetFullContent(socket);
				}
				catch
				{
					continue;
				}
				if (IsTakeCard(received.Command!))
				{
					await game.GiveCardToPlayer(JsonSerializer.Deserialize<MoveInfo>(received.Body)!.Player);
				}
				else if (IsKeepCards(received.Command!))
				{
					await game.StandCardsForPlayer(JsonSerializer.Deserialize<MoveInfo>(received.Body)!.Player);
				}
				else if (IsBet(received.Command!))
				{
					await game.PlaceBet(JsonSerializer.Deserialize<MoveInfo>(received.Body)!);
				}
				else if (IsBye(received.Command!))
				{
					await DeletePlayerFromGame(socket);
					await socket.DisconnectAsync(false);
				}
			}
		}

		async Task<bool> JoinToGame(Player player, Socket playerSocket)
		{
			try
			{
				var addPlayerSuccess = await game.AddPlayer(player, playerSocket);

				if (addPlayerSuccess)
				{
					Console.WriteLine($"{player.Name} has connected");
					await SendResponseToUser(playerSocket, JsonSerializer.SerializeToUtf8Bytes<bool>(true));
					await game.SendMessageToPlayers(Encoding.UTF8.GetBytes($"К игре присоединился {player.Name}"), playerSocket);
					return true;
				}
				else
				{
					throw new Exception();
				}
            }
			catch
			{
                await SendResponseToUser(playerSocket, JsonSerializer.SerializeToUtf8Bytes<bool>(false));
                return false;
			}
		}

		async Task DeletePlayerFromGame(Socket player)
		{
			await game.RemovePlayer(player);
		}
	}
}
