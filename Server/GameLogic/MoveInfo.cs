namespace Server.GameLogic
{
	public class MoveInfo
	{
		public Player Player { get; set; } // Информация об игроке
		public int Bet { get; set; }
		public bool IsKeepingCards { get; set; }
		public bool IsTakingCard { get; set; }
		public bool LeftGame { get; set; }
	}
}
