namespace Server.GameLogic
{
	public class GameInfo
	{
		public Player Player { get; set; } // Информация об игроке

		public List<Card> PlayerCards { get; set; } // Карты игрока
		public List<Card> DealerCards { get; set; } // Карты дилера

		public int PlayerScore => Card.CalculateTotalScore(PlayerCards);
		public int DealerScore => Card.CalculateTotalScore(DealerCards);
		public int Bet { get; set; }

		public bool IsPlayerWinner => IsGameOver && !IsTie && !IsPlayerLoser;
		public bool IsPlayerLoser => IsGameOver && ((DealerScore <= 21 && PlayerScore < DealerScore) || PlayerScore>21);
		public bool IsTie => IsGameOver && ((DealerScore == PlayerScore) || (PlayerScore > 21 && DealerScore > 21));

		public bool IsGameOver { get; set; }

		public bool CanMove { get; set; }
	}
}
