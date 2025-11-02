using PackageHelper;
using Server.GameLogic;
using System.Net.Sockets;
using System.Text;

using static PackageHelper.Package;
using static PackageHelper.Command;
using static PackageHelper.PackageFullness;
using static PackageHelper.QueryType;
using System.Text.Json;
using System.Numerics;

namespace Server
{
	public class Game
	{
		private Random _random = new Random();
		private List<Card> _deck;
		private List<Card> _dealerCards;
		readonly Semaphore sem = new(1, 1);

		private Dictionary<Socket, Player> _socketsPlayers;
		public Dictionary<Player, GameInfo> PlayersGameinfos;

		public bool IsFull => _socketsPlayers.Count == 3;
		public bool IsStarted;

		public Game()
		{
			_socketsPlayers = new();
			PlayersGameinfos = new();
			_deck = CreateDeck();
			ShuffleDeck();
		}

		public async Task GiveCardsToDealer()
		{
			while (Card.CalculateTotalScore(_dealerCards) < 17)
			{
				_dealerCards.Add(_deck[0]);
				_deck.RemoveAt(0);
			}
            foreach (var p in _socketsPlayers.Keys)
            {
                if (!p.Connected)
                {
                    await RemovePlayer(p);
                    continue;
                }

                var player = PlayersGameinfos[_socketsPlayers[p]].Player;
                PlayersGameinfos[_socketsPlayers[p]].DealerCards = _dealerCards;
                PlayersGameinfos[_socketsPlayers[p]].IsGameOver = true;
                var content = JsonSerializer.SerializeToUtf8Bytes(PlayersGameinfos[_socketsPlayers[p]]);
                await SendResponseToUser(p, content);
            }

			await Task.Delay(1000);
			await Reset();
        }

		public async Task Reset()
		{
			_deck = CreateDeck();
			ShuffleDeck();

            foreach (var p in _socketsPlayers.Keys)
            {
                if (!p.Connected)
                {
                    await RemovePlayer(p);
                    continue;
                }

                var player = PlayersGameinfos[_socketsPlayers[p]].Player;
				PlayersGameinfos[_socketsPlayers[p]] = CreateStartingInfo(player);
            }
        }

		public async Task StandCardsForPlayer(Player player)
		{
			foreach (var p in _socketsPlayers.Keys)
			{
				if (!p.Connected)
				{
					await RemovePlayer(p);
				}
			}

			var info = PlayersGameinfos.FirstOrDefault(x => x.Key.Id == player.Id).Value;
			info.CanMove = false;
            int endedPlayers = 0;
            foreach (var p in _socketsPlayers.Keys)
            {
                var pl = PlayersGameinfos[_socketsPlayers[p]].Player;
                if (PlayersGameinfos[_socketsPlayers[p]].CanMove == false)
                {
                    endedPlayers++;
                }

            }
            if (endedPlayers != _socketsPlayers.Count)
            {
                var sendContent = JsonSerializer.SerializeToUtf8Bytes(info);
                var sendPlayer = _socketsPlayers.FirstOrDefault(x => x.Value.Id == player.Id).Key;
                await SendResponseToUser(sendPlayer, sendContent);
            }
            else
            {
                await GiveCardsToDealer();
			}
		}

		public async Task PlaceBet(MoveInfo move)
		{
			foreach (var p in _socketsPlayers.Keys)
			{
				if (!p.Connected)
				{
					await RemovePlayer(p);
				}
			}

			var info = PlayersGameinfos.FirstOrDefault(x => x.Key.Id == move.Player.Id).Value;
            var playerBetting = PlayersGameinfos.FirstOrDefault(x => x.Key.Id == move.Player.Id).Key;
			playerBetting.Balance = move.Player.Balance;

            info.Bet = move.Bet;

            var sendContent = JsonSerializer.SerializeToUtf8Bytes(info);
            var sendPlayer = _socketsPlayers.FirstOrDefault(x => x.Value.Id == move.Player.Id).Key;
            await SendResponseToUser(sendPlayer, sendContent);
        }

		public async Task GiveCardToPlayer(Player player)
		{
			foreach (var p in _socketsPlayers.Keys)
			{
				if (!p.Connected)
				{
					await RemovePlayer(p);
				}
			}

			var info = PlayersGameinfos.FirstOrDefault(x => x.Key.Id == player.Id).Value;
            info.PlayerCards.Add(_deck[0]);
			_deck.RemoveAt(0);

			if(info.PlayerScore > 21)
			{
				info.CanMove = false;
			}

			int endedPlayers = 0;
            foreach (var p in _socketsPlayers.Keys)
            {
                var pl = PlayersGameinfos[_socketsPlayers[p]].Player;

				if(PlayersGameinfos[_socketsPlayers[p]].CanMove == false)
				{
					endedPlayers++;
				}

            }
			if (endedPlayers != _socketsPlayers.Count)
			{
				var sendContent = JsonSerializer.SerializeToUtf8Bytes(info);
				var sendPlayer = _socketsPlayers.FirstOrDefault(x => x.Value.Id == player.Id).Key;
				await SendResponseToUser(sendPlayer, sendContent);
			}
			else
			{
				await GiveCardsToDealer();
			}
        }

		public void ShuffleDeck()
		{
			// Перемешивание колоды карт
			int n = _deck.Count;
			_dealerCards = new List<Card>();
			while (n > 1)
			{
				n--;
				int k = _random.Next(n + 1);
				Card value = _deck[k];
				_deck[k] = _deck[n];
				_deck[n] = value;
			}
			_dealerCards.Add(_deck[0]);
			_deck.RemoveAt(0);
        }

		public async Task<bool> AddPlayer(Player playerInfo, Socket player)
		{
			try
			{
				sem.WaitOne();

				if (IsStarted)
				{
					return false;
				}

				_socketsPlayers[player] = playerInfo;
				PlayersGameinfos[playerInfo] = CreateStartingInfo(playerInfo);

                if (IsFull)
                {
                    IsStarted = true;
                }

                sem.Release();
				return true;
			}
			catch
			{
				return false;
			}
		}

		public GameInfo CreateStartingInfo(Player player)
		{
            var currentPlayerCards = new List<Card>();

            currentPlayerCards.Add(_deck[0]);
            _deck.RemoveAt(0);
            currentPlayerCards.Add(_deck[0]);
            _deck.RemoveAt(0);

			var info = new GameInfo
			{
				CanMove = true,
				IsGameOver = false,
				PlayerCards = currentPlayerCards,
				DealerCards = _dealerCards,
				Player = player
            };

			return info;
		}

		public async Task SendMessageToPlayers(byte[] message, Socket sender)
		{
			sem.WaitOne();

			foreach (var p in _socketsPlayers.Keys)
			{
				if (!p.Equals(sender)) 
					await SendResponseToUser(p, message, SendMessage);
			}

			sem.Release();
		}

		public async Task RemovePlayer(Socket player)
		{
			if (_socketsPlayers.ContainsKey(player))
			{
				Console.WriteLine($"{_socketsPlayers[player].Name} покинул игру");

				await SendMessageToPlayers(Encoding.UTF8.GetBytes($"{_socketsPlayers[player].Name} покинул игру"), player);

				var pl = _socketsPlayers[player];
				PlayersGameinfos.Remove(pl);
				_socketsPlayers.Remove(player);
			}
		}

		private List<Card> CreateDeck()
		{
			List<Card> deck = new List<Card>();

			var suits = new[] { "Hearts", "Diamonds", "Spades", "Clubs" };
			var ranks = new[] { "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A" };

			// Создание колоды карт
			foreach (var suit in suits)
			{
				foreach (var rank in ranks)
				{
					Card card = new Card(rank, suit);
					deck.Add(card);
				}
			}

			return deck;
		}
	}
}
